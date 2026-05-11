using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Common;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace CampusTrade.Application.Auth;

public class AuthService(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    ITokenService tokenService,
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
        var hasUser = !string.IsNullOrWhiteSpace(req.Username);
        var hasSid = !string.IsNullOrWhiteSpace(req.StudentId);
        if (hasUser == hasSid)
            throw new AppException("请仅填写用户名或学号其中之一");
        if (string.IsNullOrWhiteSpace(req.Password))
            throw new AppException("请输入密码");

        User? user = hasUser
            ? await users.GetByUsernameAsync(req.Username!.Trim(), ct)
            : await users.GetByStudentIdAsync(req.StudentId!.Trim(), ct);

        if (user == null || !user.IsActive)
            throw new AppException("用户名或密码错误", 401);
        if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            throw new AppException("用户名或密码错误", 401);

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
        if (string.IsNullOrWhiteSpace(req.NewPassword) || req.NewPassword.Length < 6)
            throw new AppException("新密码长度至少 6 位");
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ForgotPasswordAsync(ForgotPasswordRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.StudentId))
            throw new AppException("请输入学号");
        var user = await users.GetByStudentIdTrackedAsync(req.StudentId.Trim(), ct);
        if (user == null || string.IsNullOrWhiteSpace(user.Email) || !string.Equals(user.Email.Trim(), req.Email.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            logger.LogInformation("Forgot password: no match for studentId {Sid}", req.StudentId);
            return;
        }

        var raw = Guid.NewGuid().ToString("N");
        user.PasswordResetToken = raw;
        user.PasswordResetExpires = DateTime.UtcNow.AddHours(1);
        user.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
        logger.LogWarning("Password reset token for {Username}: {Token} (dev only — 生产环境请发邮件)", user.Username, raw);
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

    private static AuthUserDto MapUser(User u) =>
        new()
        {
            UserId = u.UserId,
            Username = u.Username,
            StudentId = u.StudentId,
            Role = u.Role,
        };
}
