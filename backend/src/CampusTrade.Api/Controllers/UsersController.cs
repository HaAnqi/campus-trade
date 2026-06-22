using CampusTrade.Application.Auth;
using CampusTrade.Api.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController(AuthService authService) : ControllerBase
{
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        return Ok(await authService.GetProfileAsync(uid, ct));
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateProfileRequest req, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        return Ok(await authService.UpdateProfileAsync(uid, req, ct));
    }
}
