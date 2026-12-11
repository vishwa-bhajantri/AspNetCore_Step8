using Project_Step8.Interfaces;
using System.Security.Claims;

namespace Project_Step8.Services
{
    public class AuthenticationCookieService : IAuthenticationCookieService
    {
        public ClaimsPrincipal? Authenticate(string? CompanyName)
        {
            if (CompanyName != "Misard")
            {
                return null;
            }

            List<Claim> claims = new List<Claim>
                     {
                            new Claim(ClaimTypes.Name, "Vishwa"),
                            new Claim(ClaimTypes.HomePhone, "123-456-7890"),
                            new Claim(ClaimTypes.Email, "vishwa@example.com"),
                            new Claim(ClaimTypes.Country, "India")
                     };

            ClaimsIdentity identity = new ClaimsIdentity(claims, "CustomAuthentication");

            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            return principal;
        }
    }
}
