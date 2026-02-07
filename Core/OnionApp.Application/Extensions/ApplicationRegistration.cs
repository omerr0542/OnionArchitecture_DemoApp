using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace OnionApp.Application.Extensions
{
    public static class ApplicationRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddMediatR(config =>
            {
                config.RegisterServicesFromAssembly(typeof(ApplicationRegistration).Assembly);
            });

            services.AddValidatorsFromAssembly(typeof(ApplicationRegistration).Assembly);

            return services;
        }
    }
}
