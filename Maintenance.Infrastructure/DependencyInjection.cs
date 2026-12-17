using Maintenance.Application.Interfaces.Repositories;
using Maintenance.Infrastructure.Identity;
using Maintenance.Infrastructure.Persistence;
using Maintenance.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Maintenance.Application.Users.Interfaces;


namespace Maintenance.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        bool enableSqlLogging = false)
    {
        services.AddDbContext<MaintenanceDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("MaintenanceConnection"));

            if (enableSqlLogging)
            {
                options.LogTo(Console.WriteLine, LogLevel.Information);
            }
        });

        services.AddIdentity<IdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<MaintenanceDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IEquipmentRepository, EquipmentRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IdentitySeeder>();
        return services;
    }
}