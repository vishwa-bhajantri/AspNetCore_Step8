using Project_Step8.Middleware;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddAuthentication().AddCookie();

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

app.UseMiddleware<CustomAuthenticationMiddleware>();

app.MapControllers();

app.Run();
