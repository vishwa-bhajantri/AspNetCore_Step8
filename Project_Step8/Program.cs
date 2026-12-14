using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Project_Step8.Interfaces;
using Project_Step8.Middleware;
using Project_Step8.Services;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IAuthenticationCookieService, AuthenticationCookieService>();

builder.Services.AddScoped<IAuthenticationJWTService, AuthenticationJWTService>();


builder.Services.AddEndpointsApiExplorer();

//builder.Services.AddAuthentication().AddCookie();
builder.Services.AddAuthentication().AddJwtBearer((jwtbeareroptions) =>
{
    // Configure JWT Bearer options here
    jwtbeareroptions.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "Misard.AuthenticationServer",
        ValidAudience = "Misard.Step8",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("AQW123456-sdfsd6f54s6fs-uytewjh55846-Fdsfs54"))
    };

    jwtbeareroptions.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            // Handle authentication failure
            Console.WriteLine(context.Exception.Message);
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            // Handle token validation success
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddSwaggerGen();

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();

//app.Use((HttpContext context, RequestDelegate next) =>
//{
//    var user = context.User;


//    string userName = context.Request.Headers["UserName"];

//    if (userName == "Vishwa")
//    {
//        var isAuthentionBefore = context.User.Identity.IsAuthenticated;

//        var claims = new List<Claim>
//        {
//            new Claim(ClaimTypes.Name, "Vishwa"),
//            new Claim(ClaimTypes.HomePhone, "123-456-7890"),
//            new Claim(ClaimTypes.Email, "vishwa@example.com"),
//            new Claim(ClaimTypes.Country, "India")
//        };

//        var identity = new ClaimsIdentity(claims, "CustomAuthentication");
//        context.User = new ClaimsPrincipal(identity);

//        var isAuthentionAfter = context.User.Identity.IsAuthenticated;

//    }

//    return next(context);
//});

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthentication();//if isAuthencated is true, then no need to call the middleware, if isAuthencated is false, then call the middleware to authenticate the user.

//if the user is authenticated, no need to call the middleware, if not authenticated, then call the middleware to authenticate the user.

//app.UseWhen((context) => context.User.Identity?.IsAuthenticated != true, app => { app.UseMiddleware<CustomAuthenticationMiddleware>(); });

app.UseWhen((context) => context.User.Identity?.IsAuthenticated != true, app => { app.UseMiddleware<CustomJWTAuthenticationMiddleware>(); });

//app.UseMiddleware<CustomAuthenticationMiddleware>();

app.MapControllers();

app.Run();
