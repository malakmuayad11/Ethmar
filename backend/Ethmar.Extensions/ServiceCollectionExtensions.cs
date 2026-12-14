using Ethmar.Data;
using Ethmar.Repository.Classes;
using Ethmar.Repository.Interfaces;
using Ethmar.Services.Authorization;
using Ethmar.Services.Classes;
using Ethmar.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace Ethmar.Extensions;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEthmarPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<EthmarContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")
            ));

        return services;
    }

    public static IServiceCollection AddEthmarCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("EthmarCorsPolicy", policy =>
            {
                policy
                    .WithOrigins(
                        "https://localhost:7290",
                        "http://localhost:5252",
                        "https://ethmar-gray.vercel.app/"
                    )
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        return services;
    }

    public static IServiceCollection AddEthmarAuth(this IServiceCollection services, IConfiguration config)
    {
        string? secretKey = config["JwtSigningKey"];

        if (string.IsNullOrWhiteSpace(secretKey))
            throw new Exception(
                "JWT Signing Key is not found in configuration.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = "EthmarAPI",
                    ValidAudience = "EthmarAPIUsers",

                    IssuerSigningKey =
                        new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(secretKey)),

                    NameClaimType = ClaimTypes.NameIdentifier
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token =
                            context.Request.Cookies["accessToken"];

                        return Task.CompletedTask;
                    }
                };
            });

        return services;
    }

    public static IServiceCollection AddEthmarPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("UserOwner", policy =>
                policy.Requirements.Add(new UserOwnerRequirement()));
        });
        services.AddScoped<IAuthorizationHandler, UserOwnerHandler>();
        return services;
    }

    public static IServiceCollection AddSaayRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IActivityRepository, ActivityRepository>();
        services.AddScoped<IUserActivityLogRepository, UserActivityLogRepository>();
        services.AddScoped<IUserTokenRepository, UserTokenRepository>();
        return services;
    }

    public static IServiceCollection AddSaayServices(this IServiceCollection services)
    {
        services.AddScoped<IHashService, ArgonPasswordHasher>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IActivityService, ActivityService>();
        services.AddScoped<IUserActivityLogService, UserActivityLogService>();
        services.AddScoped<IUserTokenService, UserTokenService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IOwnershipAuthorizationService, OwnershipAuthorizationService>();
        return services;
    }
}
