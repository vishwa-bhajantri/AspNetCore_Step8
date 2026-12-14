using Microsoft.AspNetCore.Authentication;
using Project_Step8.Interfaces;
using System.Security.Claims;

namespace Project_Step8.Middleware
{
    public class CustomJWTAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;


        public CustomJWTAuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }


        public async Task InvokeAsync(HttpContext context, IAuthenticationJWTService _jwtAuthenticateService)
        {
            var user = context.User;

            string? CompanyName = context.Request.Headers["CompanyName"];

            //ClaimsPrincipal? principal = _cookieAuthenticateService.Authenticate(CompanyName);

            string? token = _jwtAuthenticateService.GenerateToken(CompanyName);

            if(token != null)
            {
                context.Response.Headers["Authorization"] = token;
            }

            await _next(context);
        }
    }
}
