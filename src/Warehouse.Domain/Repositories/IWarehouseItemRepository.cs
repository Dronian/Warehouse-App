using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Warehouse.Domain.Entities;

namespace Warehouse.Domain.Repositories;

/// <summary>
/// Порт репозитория для агрегата WarehouseItem.
/// </summary>
public interface IWarehouseItemRepository
{
    Task<WarehouseItem?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<WarehouseItem>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(WarehouseItem item, CancellationToken ct = default);
    Task UpdateAsync(WarehouseItem item, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    
    Task<IReadOnlyList<WarehouseItem>> SearchByNameAsync(string searchTerm, CancellationToken ct = default);
    Task<IReadOnlyList<WarehouseItem>> GetItemsWithOperationOnDateAsync(DateTime date, CancellationToken ct = default);
    Task<IReadOnlyList<WarehouseItem>> GetItemsDueForDisposalByDateAsync(DateTime cutoffDate, CancellationToken ct = default);
}
