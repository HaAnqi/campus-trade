using System.Security.Claims;
using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Auth;

public interface ITokenService
{
    string CreateToken(User user);
    ClaimsPrincipal? ValidateToken(string token);
}
