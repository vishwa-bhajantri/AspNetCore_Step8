using System.Security.Claims;

namespace Project_Step8.Interfaces
{
    public interface IAuthenticationCookieService
    {
        ClaimsPrincipal? Authenticate(string? CompanyName);
    }
}
