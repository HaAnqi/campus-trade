using CampusTrade.Application.Auth;
using CampusTrade.Api.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AuthService authService) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req, CancellationToken ct)
    {
        await authService.RegisterAsync(req, ct);
        return Ok(new { message = "注册成功" });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest req, CancellationToken ct)
    {
        var res = await authService.LoginAsync(req, ct);
        return Ok(res);
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        await authService.ChangePasswordAsync(uid, req, ct);
        return Ok(new { message = "密码已更新" });
    }

    [HttpPost("send-change-password-code")]
    [Authorize]
    public async Task<IActionResult> SendChangePasswordCode(CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        await authService.SendChangePasswordCodeAsync(uid, ct);
        return Ok(new { message = "验证码已发送（若未配置 SMTP 授权码，请查看后端控制台日志）" });
    }

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest req, CancellationToken ct)
    {
        await authService.SendForgotPasswordCodeAsync(req, ct);
        return Ok(new { message = "验证码已发送至您的邮箱" });
    }

    [HttpPost("reset-password-with-code")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPasswordWithCode([FromBody] ResetPasswordWithCodeRequest req, CancellationToken ct)
    {
        await authService.ResetPasswordWithCodeAsync(req, ct);
        return Ok(new { message = "密码已重置" });
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest req, CancellationToken ct)
    {
        await authService.ResetPasswordAsync(req, ct);
        return Ok(new { message = "密码已重置" });
    }
}
