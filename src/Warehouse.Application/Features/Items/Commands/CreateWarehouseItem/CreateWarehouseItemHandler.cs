using MediatR;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;
using Warehouse.Domain.ValueObjects;

namespace Warehouse.Application.Features.Items.Commands.CreateWarehouseItem;

public sealed class CreateWarehouseItemHandler : IRequestHandler<CreateWarehouseItemCommand, Guid>
{
    private readonly IWarehouseItemRepository _repository;

    public CreateWarehouseItemHandler(IWarehouseItemRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateWarehouseItemCommand request, CancellationToken cancellationToken)
    {
        var unit = UnitOfMeasure.Parse(request.UnitCode);
        var item = WarehouseItem.Create(request.Name, request.Sku, unit, request.Price);

        await _repository.AddAsync(item, cancellationToken);

        return item.Id;
    }
}
