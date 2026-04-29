using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Warehouse.Application.Features.Items.Queries.GetAllItems;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Features.Items.Queries.GetItemsForDisposal;

public sealed class GetItemsForDisposalHandler : IRequestHandler<GetItemsForDisposalQuery, IReadOnlyList<ItemDto>>
{
    private readonly IWarehouseItemRepository _repository;

    public GetItemsForDisposalHandler(IWarehouseItemRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public async Task<IReadOnlyList<ItemDto>> Handle(GetItemsForDisposalQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetItemsDueForDisposalByDateAsync(request.CutoffDate, cancellationToken);

        return items
            .Select(i => new ItemDto(
                i.Id, i.Name, i.Sku, i.Unit.ToString(), i.Price, i.CurrentStock, i.CreatedAt, i.DisposalDate))
            .ToList()
            .AsReadOnly();
    }
}
