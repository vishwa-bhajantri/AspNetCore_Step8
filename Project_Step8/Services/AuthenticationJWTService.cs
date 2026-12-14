using Microsoft.IdentityModel.Tokens;
using Project_Step8.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Project_Step8.Services
{
    public class AuthenticationJWTService : IAuthenticationJWTService
    {
        public string? GenerateToken(string? CompanyName)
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
                            new Claim(ClaimTypes.Country, "India"),
                            new Claim(ClaimTypes.Role, "Admin"),
                     };

            var MyKey = "AQW123456-sdfsd6f54s6fs-uytewjh55846-Fdsfs54";
            var scecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(MyKey));

            //security algorithm
            var creds = new SigningCredentials(scecurityKey, SecurityAlgorithms.HmacSha256);

            //creating Token
            var JWTtokenObject = new JwtSecurityToken(
                issuer:"Misard.AuthenticationServer",
                audience: "Misard.Step8",
                claims: claims, 
                expires: DateTime.UtcNow.AddMinutes(30), 
                signingCredentials: creds);

            //JWT Token Object to String
            string str = new JwtSecurityTokenHandler().WriteToken(JWTtokenObject);

            return str;
        }
    }
}
