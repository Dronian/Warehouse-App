using System;
using System.Collections.Generic;
using MediatR;
using Warehouse.Application.Features.Items.Queries.GetAllItems;

namespace Warehouse.Application.Features.Items.Queries.GetItemsForDisposal;

public sealed record GetItemsForDisposalQuery(DateTime CutoffDate) : IRequest<IReadOnlyList<ItemDto>>;
