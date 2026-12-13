using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ethmar.Data;
using Ethmar.Repository.Interfaces;
using Ethmar.Repository.Classes;
using Ethmar.Services.Interfaces;
using Ethmar.Services.Classes;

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

    public static IServiceCollection AddSaayRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IActivityRepository, ActivityRepository>();
        services.AddScoped<IUserActivityLogRepository, UserActivityLogRepository>();
        return services;
    }

    public static IServiceCollection AddSaayServices(this IServiceCollection services)
    {
        services.AddScoped<IHashService, ArgonPasswordHasher>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IActivityService, ActivityService>();
        services.AddScoped<IUserActivityLogService, UserActivityLogService>();
        return services;
    }
}
