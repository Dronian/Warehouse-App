using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Features.Items.Commands.DeleteWarehouseItem;

public sealed class DeleteWarehouseItemHandler : IRequestHandler<DeleteWarehouseItemCommand>
{
    private readonly IWarehouseItemRepository _repository;

    public DeleteWarehouseItemHandler(IWarehouseItemRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public async Task Handle(DeleteWarehouseItemCommand request, CancellationToken cancellationToken)
    {
        await _repository.DeleteAsync(request.ItemId, cancellationToken);
    }
}
