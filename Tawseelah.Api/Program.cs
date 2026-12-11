
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Tawseelah.Application;
using Tawseelah.Infrastructure;
using Tawseelah.Api.Middleware;
using Tawseelah.Api.Realtime;
using Tawseelah.Api.HealthChecks;
using Tawseelah.Api.Services;
using Tawseelah.Application.Abstractions;
using Tawseelah.Infrastructure.Authentication;
// 1. BOOTSTRAP: Load config, logging, and Kestrel
var builder = WebApplication.CreateBuilder(args);

// 2. SERVICES (Add...): Register dependencies in DI
builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddSignalR();
builder.Services.AddSingleton<IRideUpdatesPublisher, SignalRRideUpdatesPublisher>();
builder.Services.AddHealthChecks()
    .AddCheck<PostgresHealthCheck>("postgresql");

var jwtConfiguration = builder.Configuration.GetSection(JwtOptions.SectionName);
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        var jwtOptions = jwtConfiguration.Get<JwtOptions>() ?? new JwtOptions();
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            RoleClaimType = "role",
            NameClaimType = "sub",
            ClockSkew = TimeSpan.FromSeconds(30)
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(accessToken) &&
                    context.HttpContext.Request.Path.StartsWithSegments("/hubs/rides"))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

// --- FREEZE DI CONTAINER ---
var app = builder.Build();

// 3. PIPELINE (Use... / Map...): Order matters

app.UseExceptionHandler();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();


if (app.Environment.IsDevelopment())
{
    // Dev-only middleware (e.g., Swagger / OpenAPI) goes here
    
    app.MapOpenApi();
    app.MapScalarApiReference();
}

//app.UseHttpsRedirection();
// Later, when I add JWT auth:
// app.UseAuthentication();
// app.UseAuthorization();
app.MapControllers();
app.MapHub<RideHub>("/hubs/rides");
app.MapHealthChecks("/health").AllowAnonymous();

// 4. START SERVER: Listen for HTTP requests until shutdown
app.Run();

public partial class Program
{
}