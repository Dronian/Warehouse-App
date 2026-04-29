using System;
using System.Collections.Generic;
using MediatR;
using Warehouse.Application.Features.Items.Queries.GetAllItems;

namespace Warehouse.Application.Features.Items.Queries.SearchItemsByOperationDate;

public sealed record SearchItemsByOperationDateQuery(DateTime Date) : IRequest<IReadOnlyList<ItemDto>>;
