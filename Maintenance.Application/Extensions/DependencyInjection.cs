using Maintenance.Application.Interfaces.Services;
using Maintenance.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using Maintenance.Application.Validators.Equipment;
using Maintenance.Application.Interfaces.Servicses;

namespace Maintenance.Application.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            services.AddScoped<IEquipmentService, EquipmentService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IUserService, UserService>();
            services.AddValidatorsFromAssemblyContaining<EquipmentCreateDtoValidator>();
            return services;
        }
    }
}
