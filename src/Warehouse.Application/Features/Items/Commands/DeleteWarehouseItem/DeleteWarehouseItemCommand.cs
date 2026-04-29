using MediatR;

namespace Warehouse.Application.Features.Items.Commands.DeleteWarehouseItem;

public sealed record DeleteWarehouseItemCommand(Guid ItemId) : IRequest;
