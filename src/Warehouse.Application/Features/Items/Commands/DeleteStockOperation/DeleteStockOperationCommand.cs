using MediatR;

namespace Warehouse.Application.Features.Items.Commands.DeleteStockOperation;

public sealed record DeleteStockOperationCommand(Guid ItemId, Guid OperationId) : IRequest;
