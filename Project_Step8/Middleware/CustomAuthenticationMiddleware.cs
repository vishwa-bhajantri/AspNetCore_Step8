using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace Project_Step8.Middleware
{
    public class CustomAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        public CustomAuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }


        public async Task InvokeAsync(HttpContext context)
        {
            var user = context.User;


            string? CompanyName = context.Request.Headers["CompanyName"];

            //string userName = "Vishwa";

            if (CompanyName == "Misard")
            {
                var isAuthentionBefore = context.User.Identity?.IsAuthenticated;

                var claims = new List<Claim>
                     {
                            new Claim(ClaimTypes.Name, "Vishwa"),
                            new Claim(ClaimTypes.HomePhone, "123-456-7890"),
                            new Claim(ClaimTypes.Email, "vishwa@example.com"),
                            new Claim(ClaimTypes.Country, "India")
                     };

                var identity = new ClaimsIdentity(claims, "CustomAuthentication");

                //context.User = new ClaimsPrincipal(identity);

                var principal = new ClaimsPrincipal(identity);

                await context.SignInAsync(principal);

                context.User = principal;

                var isAuthentionAfter = context.User.Identity?.IsAuthenticated;

            }

            await _next(context);
        }
    }
}
