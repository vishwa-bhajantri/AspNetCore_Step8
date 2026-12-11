using Microsoft.AspNetCore.Authentication;
using Project_Step8.Interfaces;
using System.Security.Claims;

namespace Project_Step8.Middleware
{
    public class CustomAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        //private readonly IAuthenticationCookieService _cookieAuthenticateService;

        public CustomAuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
            //_cookieAuthenticateService = cookieAuthenticateService;
        }


        public async Task InvokeAsync(HttpContext context, IAuthenticationCookieService _cookieAuthenticateService)
        {
            var user = context.User;

            string? CompanyName = context.Request.Headers["CompanyName"];

            ClaimsPrincipal? principal = _cookieAuthenticateService.Authenticate(CompanyName);

            await context.SignInAsync(principal);

            context.User = principal;

            var isAuthentionAfter = context.User.Identity?.IsAuthenticated;

            await _next(context);
        }
    }
}
