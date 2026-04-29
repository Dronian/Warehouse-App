using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;
using Warehouse.Infrastructure.Persistence;

namespace Warehouse.Infrastructure.Repositories;

public sealed class WarehouseItemRepository : JsonFileRepositoryBase<WarehouseItem>, IWarehouseItemRepository
{
    public WarehouseItemRepository() : base("warehouse.json") { }

    public async Task<WarehouseItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var items = await LoadAllAsync(ct);
        return items.FirstOrDefault(x => x.Id == id);
    }

    public async Task<IReadOnlyList<WarehouseItem>> GetAllAsync(CancellationToken ct = default) =>
        await LoadAllAsync(ct);

    public async Task AddAsync(WarehouseItem item, CancellationToken ct = default)
    {
        var items = await LoadAllAsync(ct);
        if (items.Any(x => x.Id == item.Id || x.Sku == item.Sku))
            throw new InvalidOperationException("Товар с таким ID или артикулом уже существует");

        items.Add(item);
        await SaveAllAsync(items, ct);
    }

    public async Task UpdateAsync(WarehouseItem item, CancellationToken ct = default)
    {
        var items = await LoadAllAsync(ct);
        var index = items.FindIndex(x => x.Id == item.Id);
        if (index < 0)
            throw new KeyNotFoundException($"Товар {item.Id} не найден");

        items[index] = item;
        await SaveAllAsync(items, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var items = await LoadAllAsync(ct);
        var item = items.FirstOrDefault(x => x.Id == id)
            ?? throw new KeyNotFoundException($"Товар {id} не найден");

        items.Remove(item);
        await SaveAllAsync(items, ct);
    }

    public async Task<IReadOnlyList<WarehouseItem>> SearchByNameAsync(string searchTerm, CancellationToken ct = default)
    {
        var items = await LoadAllAsync(ct);
        return items.Where(x => x.MatchesNameSearch(searchTerm)).ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<WarehouseItem>> GetItemsWithOperationOnDateAsync(DateTime date, CancellationToken ct = default)
    {
        var items = await LoadAllAsync(ct);
        return items.Where(x => x.HasOperationOnDate(date)).ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<WarehouseItem>> GetItemsDueForDisposalByDateAsync(DateTime cutoffDate, CancellationToken ct = default)
    {
        var items = await LoadAllAsync(ct);
        return items.Where(x => x.IsDueForDisposalByDate(cutoffDate)).ToList().AsReadOnly();
    }
}
