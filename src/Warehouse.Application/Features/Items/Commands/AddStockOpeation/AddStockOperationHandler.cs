using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;

namespace Warehouse.Application.Features.Items.Commands.AddStockOperation
{
    public sealed class AddStockOperationHandler : IRequestHandler<AddStockOperationCommand>
    {
        private readonly IWarehouseItemRepository _repo;

        public AddStockOperationHandler(IWarehouseItemRepository repo) => _repo = repo;

        public async Task Handle(AddStockOperationCommand request, CancellationToken cancellationToken)
        {
            var item = await _repo.GetByIdAsync(request.ItemId, cancellationToken)
                ?? throw new KeyNotFoundException("Товар не найден");

            switch (request.Type)
            {
                case OperationType.Receipt:
                    item.AddReceipt(request.Date, request.Quantity, request.Note);
                    break;
                case OperationType.Shipment:
                    item.AddShipment(request.Date, request.Quantity, request.Note);
                    break;
                case OperationType.Disposal:
                    item.AddDisposal(request.Date, request.Quantity, request.Reason ?? "Утилизация");
                    break;
            }

            await _repo.UpdateAsync(item, cancellationToken);
        }
    }
}
