using MediatR;

namespace Warehouse.Application.Features.Items.Commands.CreateWarehouseItem
{
    /// <summary>
    /// Команда создания товара (CQRS Command - изменяет состояние)
    /// </summary>
    public sealed record CreateWarehouseItemCommand(
        string Name,
        string Sku,
        string UnitCode,
        decimal Price
    ) : IRequest<Guid>;
}
