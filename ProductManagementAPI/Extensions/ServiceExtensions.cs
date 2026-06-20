using FluentValidation;
using FluentValidation.AspNetCore;
using ProductManagementAPI.Application.Validators;

namespace ProductManagementAPI.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation();

            services.AddValidatorsFromAssemblyContaining<ProductValidator>();

            return services;
        }
    }
}