using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace CampusTrade.Api.Auth;

public static class UserContext
{
    public static int GetUserId(ClaimsPrincipal user)
    {
        var id =
            user.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (id == null || !int.TryParse(id, out var uid))
            throw new UnauthorizedAccessException();
        return uid;
    }
}
