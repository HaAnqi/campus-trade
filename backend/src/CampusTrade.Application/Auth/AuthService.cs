using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Common;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;
using System.Net;
using Microsoft.Extensions.Logging;

namespace CampusTrade.Application.Auth;

public class AuthService(
    IUserRepository users,
    IProductRepository products,
    IOrderRepository orders,
    IUnitOfWork unitOfWork,
    ITokenService tokenService,
    IEmailService emailService,
    Microsoft.Extensions.Options.IOptions<EmailOptions> emailOptions,
    ILogger<AuthService> logger)
{
    public async Task RegisterAsync(RegisterRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password) || string.IsNullOrWhiteSpace(req.StudentId))
            throw new AppException("用户名、密码与学号不能为空");
        if (await users.GetByUsernameAsync(req.Username.Trim(), ct) != null)
            throw new AppException("用户名已存在");
        if (await users.GetByStudentIdAsync(req.StudentId.Trim(), ct) != null)
            throw new AppException("学号已被注册");

        var user = new User
        {
            Username = req.Username.Trim(),
            StudentId = req.StudentId.Trim(),
            Email = string.IsNullOrWhiteSpace(req.Email) ? null : req.Email.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Role = DomainConstants.Roles.User,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        users.Add(user);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest req, CancellationToken ct = default)
    {
        var hasEmail = !string.IsNullOrWhiteSpace(req.Email);
        var hasUser = !string.IsNullOrWhiteSpace(req.Username);
        var hasSid = !string.IsNullOrWhiteSpace(req.StudentId);
        var modes = new[] { hasEmail, hasUser, hasSid }.Count(x => x);
        if (modes != 1)
            throw new AppException("请仅填写邮箱、用户名或学号其中之一");
        if (string.IsNullOrWhiteSpace(req.Password))
            throw new AppException("请输入密码");

        User? user = null;
        if (hasEmail)
            user = await users.GetByEmailAsync(req.Email!.Trim(), ct);
        else if (hasUser)
        {
            var loginName = req.Username!.Trim();
            user = loginName.Contains('@', StringComparison.Ordinal)
                ? await users.GetByEmailAsync(loginName, ct)
                : await users.GetByUsernameAsync(loginName, ct);
        }
        else
            user = await users.GetByStudentIdAsync(req.StudentId!.Trim(), ct);

        if (user == null || !user.IsActive)
            throw new AppException("用户名或密码错误", 401);
        if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            throw new AppException("用户名或密码错误", 401);

        await users.TouchLastActiveAsync(user.UserId, ct);

        var token = tokenService.CreateToken(user);
        return new LoginResponse
        {
            Token = token,
            User = MapUser(user),
        };
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordRequest req, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(userId, ct) ?? throw new AppException("用户不存在", 404);
        if (!BCrypt.Net.BCrypt.Verify(req.CurrentPassword, user.PasswordHash))
            throw new AppException("当前密码不正确", 400);
        if (string.IsNullOrWhiteSpace(req.VerificationCode))
            throw new AppException("请输入邮箱验证码", 400);
        if (user.PasswordChangeCode == null || user.PasswordChangeCodeExpires == null || user.PasswordChangeCodeExpires < DateTime.UtcNow)
            throw new AppException("验证码已过期，请重新获取", 400);
        if (!string.Equals(user.PasswordChangeCode, req.VerificationCode.Trim(), StringComparison.Ordinal))
            throw new AppException("验证码不正确", 400);
        if (string.IsNullOrWhiteSpace(req.NewPassword) || req.NewPassword.Length < 6)
            throw new AppException("新密码长度至少 6 位");
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
        user.PasswordChangeCode = null;
        user.PasswordChangeCodeExpires = null;
        user.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SendChangePasswordCodeAsync(int userId, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(userId, ct) ?? throw new AppException("用户不存在", 404);
        if (string.IsNullOrWhiteSpace(user.Email))
            throw new AppException("请先在个人信息中绑定邮箱", 400);

        var code = Random.Shared.Next(100000, 999999).ToString();
        user.PasswordChangeCode = code;
        user.PasswordChangeCodeExpires = DateTime.UtcNow.AddMinutes(10);
        user.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        await SendVerificationEmailAsync(user.Email!, user.Username, "修改密码", code, ct);
    }

    private async Task SendVerificationEmailAsync(
        string email,
        string username,
        string purpose,
        string code,
        CancellationToken ct)
    {
        var subject = $"【校园二手】{purpose}验证码";
        var body = $"""
            <p>您好，{WebUtility.HtmlEncode(username)}：</p>
            <p>您正在进行{purpose}操作，验证码为：</p>
            <p style="font-size:24px;font-weight:bold;letter-spacing:4px;">{code}</p>
            <p>验证码 10 分钟内有效，请勿泄露。如非本人操作请忽略本邮件。</p>
            <p style="color:#64748b;font-size:12px;">官方发件邮箱：{emailOptions.Value.FromAddress}</p>
            """;
        try
        {
            if (string.IsNullOrWhiteSpace(emailOptions.Value.Password))
            {
                logger.LogWarning("SMTP 未配置，{Purpose} 验证码 {Code} -> {Email}", purpose, code, email);
                throw new AppException("官方邮箱 SMTP 未配置，无法发送验证码，请联系管理员", 503);
            }

            await emailService.SendAsync(email, subject, body, ct);
            logger.LogInformation("{Purpose} 验证码已发送至 {Email}", purpose, email);
        }
        catch (AppException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{Purpose} 邮件发送失败，验证码 {Code} -> {Email}", purpose, code, email);
            throw new AppException("验证码发送失败，请检查邮箱是否正确、查看垃圾箱，或稍后重试", 503);
        }
    }

    public async Task ForgotPasswordAsync(ForgotPasswordRequest req, CancellationToken ct = default)
        => await SendForgotPasswordCodeAsync(req, ct);

    public async Task SendForgotPasswordCodeAsync(ForgotPasswordRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.StudentId))
            throw new AppException("请输入学号");
        if (string.IsNullOrWhiteSpace(req.Email))
            throw new AppException("请输入邮箱");

        var user = await users.GetByStudentIdTrackedAsync(req.StudentId.Trim(), ct);
        if (user == null || string.IsNullOrWhiteSpace(user.Email)
            || !string.Equals(user.Email.Trim(), req.Email.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new AppException("学号与邮箱不匹配，请检查后重试", 400);

        var code = Random.Shared.Next(100000, 999999).ToString();
        user.PasswordResetToken = code;
        user.PasswordResetExpires = DateTime.UtcNow.AddMinutes(10);
        user.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        await SendVerificationEmailAsync(user.Email!, user.Username, "找回密码", code, ct);
    }

    public async Task ResetPasswordWithCodeAsync(ResetPasswordWithCodeRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.StudentId) || string.IsNullOrWhiteSpace(req.Email))
            throw new AppException("学号或邮箱无效", 400);
        if (string.IsNullOrWhiteSpace(req.VerificationCode))
            throw new AppException("请输入验证码", 400);
        if (string.IsNullOrWhiteSpace(req.NewPassword) || req.NewPassword.Length < 6)
            throw new AppException("新密码长度至少 6 位");

        var user = await users.GetByStudentIdTrackedAsync(req.StudentId.Trim(), ct)
            ?? throw new AppException("学号与邮箱不匹配", 400);
        if (string.IsNullOrWhiteSpace(user.Email)
            || !string.Equals(user.Email.Trim(), req.Email.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new AppException("学号与邮箱不匹配", 400);
        if (user.PasswordResetToken == null || user.PasswordResetExpires == null || user.PasswordResetExpires < DateTime.UtcNow)
            throw new AppException("验证码已过期，请重新获取", 400);
        if (!string.Equals(user.PasswordResetToken, req.VerificationCode.Trim(), StringComparison.Ordinal))
            throw new AppException("验证码不正确", 400);

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetExpires = null;
        user.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Token) || string.IsNullOrWhiteSpace(req.NewPassword))
            throw new AppException("令牌或新密码无效");
        if (req.NewPassword.Length < 6)
            throw new AppException("新密码长度至少 6 位");

        var user = await users.GetByPasswordResetTokenAsync(req.Token.Trim(), ct)
            ?? throw new AppException("重置链接无效或已过期", 400);
        if (user.PasswordResetExpires == null || user.PasswordResetExpires < DateTime.UtcNow)
            throw new AppException("重置链接无效或已过期", 400);

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetExpires = null;
        user.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<UserProfileDto> GetProfileAsync(int userId, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(userId, ct) ?? throw new AppException("用户不存在", 404);
        return await MapProfileAsync(user, ct);
    }

    public async Task<UserProfileDto> UpdateProfileAsync(int userId, UpdateProfileRequest req, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(userId, ct) ?? throw new AppException("用户不存在", 404);
        if (req.Email != null)
            user.Email = string.IsNullOrWhiteSpace(req.Email) ? null : req.Email.Trim();
        if (req.Phone != null)
            user.Phone = string.IsNullOrWhiteSpace(req.Phone) ? null : req.Phone.Trim();
        if (req.RealName != null)
            user.RealName = string.IsNullOrWhiteSpace(req.RealName) ? null : req.RealName.Trim();
        if (req.Avatar != null)
            user.Avatar = string.IsNullOrWhiteSpace(req.Avatar) ? null : req.Avatar.Trim();
        user.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
        return await MapProfileAsync(user, ct);
    }

    public Task TouchActiveAsync(int userId, CancellationToken ct = default) =>
        users.TouchLastActiveAsync(userId, ct);

    public async Task<UserPresenceDto> GetPresenceAsync(int userId, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(userId, ct) ?? throw new AppException("用户不存在", 404);
        return new UserPresenceDto
        {
            UserId = user.UserId,
            IsOnline = UserPresence.IsOnline(user.LastActiveAt),
            LastActiveAt = user.LastActiveAt,
        };
    }

    private static AuthUserDto MapUser(User u) =>
        new()
        {
            UserId = u.UserId,
            Username = u.Username,
            StudentId = u.StudentId,
            Role = u.Role,
            Avatar = u.Avatar,
        };

    private async Task<UserProfileDto> MapProfileAsync(User u, CancellationToken ct) =>
        new()
        {
            UserId = u.UserId,
            Username = u.Username,
            StudentId = u.StudentId,
            Email = u.Email,
            Phone = u.Phone,
            RealName = u.RealName,
            Role = u.Role,
            CreditScore = u.CreditScore,
            CreatedAt = u.CreatedAt,
            Avatar = u.Avatar,
            OnSaleCount = await products.CountOnSaleBySellerAsync(u.UserId, ct),
            CompletedBuyCount = await orders.CountCompletedBuysAsync(u.UserId, ct),
            CompletedSellCount = await orders.CountCompletedSellsAsync(u.UserId, ct),
        };
}
