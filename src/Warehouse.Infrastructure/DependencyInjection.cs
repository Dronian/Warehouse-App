using Microsoft.Extensions.DependencyInjection;
using Warehouse.Domain.Repositories;
using Warehouse.Infrastructure.Repositories;

namespace Warehouse.Infrastructure;

/// <summary>
/// Регистрация инфраструктурных зависимостей.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IWarehouseItemRepository, WarehouseItemRepository>();
        return services;
    }
}
