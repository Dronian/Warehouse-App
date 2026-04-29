using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Features.Items.Queries.GetAllItems;

public sealed class GetAllItemsHandler : IRequestHandler<GetAllItemsQuery, IReadOnlyList<ItemDto>>
{
    private readonly IWarehouseItemRepository _repository;

    public GetAllItemsHandler(IWarehouseItemRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public async Task<IReadOnlyList<ItemDto>> Handle(GetAllItemsQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync(cancellationToken);

        return items
            .Select(i => new ItemDto(
                i.Id, i.Name, i.Sku, i.Unit.ToString(), i.Price, i.CurrentStock, i.CreatedAt, i.DisposalDate))
            .ToList()
            .AsReadOnly();
    }
}
