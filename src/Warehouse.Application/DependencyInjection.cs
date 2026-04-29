using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Warehouse.Application.Common.Behaviors;
using MediatR;
using FluentValidation;

namespace Warehouse.Application
{
    /// <summary>
    /// Регистрация сервисов Application слоя в DI-контейнере
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg => 
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            });
            
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            
            return services;
        }
    }
}
