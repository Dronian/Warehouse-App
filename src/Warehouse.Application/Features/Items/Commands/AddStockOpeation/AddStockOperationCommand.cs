using System;
using MediatR;
using Warehouse.Domain.Entities;

namespace Warehouse.Application.Features.Items.Commands.AddStockOperation
{
    public sealed record AddStockOperationCommand(
        Guid ItemId,
        OperationType Type,
        DateTime Date,
        decimal Quantity,
        string? Note,
        string? Reason) : IRequest;
}
