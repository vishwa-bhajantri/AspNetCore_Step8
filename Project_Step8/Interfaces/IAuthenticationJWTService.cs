using System.Security.Claims;

namespace Project_Step8.Interfaces
{
    public interface IAuthenticationJWTService
    {
        string? GenerateToken(string? CompanyName);
    }
}
