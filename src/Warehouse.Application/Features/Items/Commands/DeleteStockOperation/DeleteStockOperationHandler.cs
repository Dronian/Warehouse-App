using MediatR;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Features.Items.Commands.DeleteStockOperation;

public sealed class DeleteStockOperationHandler : IRequestHandler<DeleteStockOperationCommand>
{
    private readonly IWarehouseItemRepository _repo;

    public DeleteStockOperationHandler(IWarehouseItemRepository repo)
    {
        ArgumentNullException.ThrowIfNull(repo);
        _repo = repo;
    }

    public async Task Handle(DeleteStockOperationCommand request, CancellationToken cancellationToken)
    {
        var item = await _repo.GetByIdAsync(request.ItemId, cancellationToken)
                   ?? throw new KeyNotFoundException($"Item not found: {request.ItemId}");

        item.RemoveOperation(request.OperationId);
        await _repo.UpdateAsync(item, cancellationToken);
    }
}
