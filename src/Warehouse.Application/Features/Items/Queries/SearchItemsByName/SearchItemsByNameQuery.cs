using System.Collections.Generic;
using MediatR;
using Warehouse.Application.Features.Items.Queries.GetAllItems;

namespace Warehouse.Application.Features.Items.Queries.SearchItemsByName;

public sealed record SearchItemsByNameQuery(string SearchTerm) : IRequest<IReadOnlyList<ItemDto>>;
