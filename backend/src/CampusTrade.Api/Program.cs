using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CampusTrade.Api.Middleware;
using CampusTrade.Application;
using CampusTrade.Application.Auth;
using CampusTrade.Infrastructure;
using CampusTrade.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);

var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("Jwt 配置缺失");
builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ClockSkew = TimeSpan.FromMinutes(2),
            NameClaimType = JwtRegisteredClaimNames.Sub,
            RoleClaimType = ClaimTypes.Role,
        };
    });
builder.Services.AddAuthorization();

var corsSection = builder.Configuration.GetSection("Cors");
var corsAllowAny = corsSection.GetValue<bool>("AllowAnyOrigin");
var corsOrigins = corsSection.GetSection("AllowedOrigins").Get<string[]>() ?? [];
var devLocal = new[] { "http://localhost:5173", "http://127.0.0.1:5173" };
builder.Services.AddCors(o =>
{
    o.AddPolicy(
        "frontend",
        p =>
        {
            if (corsAllowAny)
            {
                p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                return;
            }

            var origins = builder.Environment.IsDevelopment()
                ? corsOrigins.Union(devLocal, StringComparer.OrdinalIgnoreCase).ToArray()
                : corsOrigins;
            if (origins.Length == 0)
            {
                p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                return;
            }

            p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
        });
});

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseForwardedHeaders();
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("frontend");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapControllers();

await DataSeeder.SeedAsync(app.Services);

app.Run();
