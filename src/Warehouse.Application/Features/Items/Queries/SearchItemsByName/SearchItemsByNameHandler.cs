using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Warehouse.Application.Features.Items.Queries.GetAllItems;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Features.Items.Queries.SearchItemsByName;

public sealed class SearchItemsByNameHandler : IRequestHandler<SearchItemsByNameQuery, IReadOnlyList<ItemDto>>
{
    private readonly IWarehouseItemRepository _repo;

    public SearchItemsByNameHandler(IWarehouseItemRepository repo)
    {
        ArgumentNullException.ThrowIfNull(repo);
        _repo = repo;
    }

    public async Task<IReadOnlyList<ItemDto>> Handle(SearchItemsByNameQuery request, CancellationToken ct)
    {
        var items = await _repo.SearchByNameAsync(request.SearchTerm, ct);
        
        return items
            .Select(i => new ItemDto(
                i.Id, i.Name, i.Sku, i.Unit.ToString(), i.Price, i.CurrentStock, i.CreatedAt, i.DisposalDate))
            .ToList()
            .AsReadOnly();
    }
}
