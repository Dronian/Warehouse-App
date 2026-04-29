using System.Collections.Generic;
using MediatR;

namespace Warehouse.Application.Features.Items.Queries.GetAllItems;

public sealed record GetAllItemsQuery : IRequest<IReadOnlyList<ItemDto>>;

public sealed record ItemDto(
    Guid Id,
    string Name,
    string Sku,
    string Unit,
    decimal Price,
    decimal CurrentStock,
    DateTime CreatedAt,
    DateTime? DisposalDate
);
