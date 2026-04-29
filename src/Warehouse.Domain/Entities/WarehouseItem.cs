using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Warehouse.Domain.ValueObjects;

namespace Warehouse.Domain.Entities;

/// <summary>
/// Агрегат-корень "Товар на складе". Управляет состоянием и операциями.
/// </summary>
public sealed class WarehouseItem
{
    private const int MaxNameLength = 200;
    private const int MaxSkuLength = 50;
    private const decimal MinPrice = 0.01m;

    [JsonInclude] private List<StockOperation> _operations = new();
    [JsonInclude] private decimal _currentStock;

    [JsonConstructor]
    private WarehouseItem(Guid id, string name, string sku, UnitOfMeasure unit, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название товара не может быть пустым", nameof(name));
        if (name.Length > MaxNameLength)
            throw new ArgumentException($"Название не может превышать {MaxNameLength} символов", nameof(name));
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("Артикул не может быть пустым", nameof(sku));
        if (sku.Length > MaxSkuLength)
            throw new ArgumentException($"Артикул не может превышать {MaxSkuLength} символов", nameof(sku));
        if (price < MinPrice)
            throw new ArgumentException($"Цена не может быть меньше {MinPrice}", nameof(price));

        Id = id;
        Name = name.Trim();
        Sku = sku.Trim().ToUpperInvariant();
        Unit = unit;
        Price = price;
        _currentStock = 0;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; }
    public string Name { get; private set; }
    public string Sku { get; private set; }
    public UnitOfMeasure Unit { get; }
    public decimal Price { get; private set; }
    public decimal CurrentStock => _currentStock;
    public IReadOnlyCollection<StockOperation> Operations => _operations.AsReadOnly();
    public DateTime CreatedAt { get; }
    public DateTime? DisposalDate { get; private set; }

    /// <summary>
    /// Фабричный метод создания товара.
    /// </summary>
    public static WarehouseItem Create(string name, string sku, UnitOfMeasure unit, decimal price)
    {
        return new WarehouseItem(Guid.NewGuid(), name, sku, unit, price);
    }

    public void AddReceipt(DateTime date, decimal quantity, string? note = null)
    {
        ValidateOperationQuantity(quantity);
        var operation = StockOperation.CreateReceipt(Id, date, quantity, note);
        _operations.Add(operation);
        _currentStock += quantity;
    }

    public void AddShipment(DateTime date, decimal quantity, string? note = null)
    {
        ValidateOperationQuantity(quantity);
        EnsureSufficientStock(quantity, "отгрузки");
        var operation = StockOperation.CreateShipment(Id, date, quantity, note);
        _operations.Add(operation);
        _currentStock -= quantity;
    }

    public void AddDisposal(DateTime date, decimal quantity, string reason)
    {
        ValidateOperationQuantity(quantity);
        EnsureSufficientStock(quantity, "утилизации");
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Причина утилизации обязательна", nameof(reason));

        var operation = StockOperation.CreateDisposal(Id, date, quantity, reason);
        _operations.Add(operation);
        _currentStock -= quantity;

        if (_currentStock == 0)
            DisposalDate = date;
    }

    public void RemoveOperation(Guid operationId)
    {
        var operation = _operations.Find(op => op.Id == operationId)
            ?? throw new InvalidOperationException($"Операция {operationId} не найдена");

        _currentStock -= operation.GetStockImpact();
        _operations.Remove(operation);

        if (_currentStock > 0)
            DisposalDate = null;
    }

    public void UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName) || newName.Length > MaxNameLength)
            throw new ArgumentException("Некорректное название товара");
        Name = newName.Trim();
    }

    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice < MinPrice)
            throw new ArgumentException($"Цена не может быть меньше {MinPrice}");
        Price = newPrice;
    }

    public bool MatchesNameSearch(string searchTerm) =>
        Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase);

    public bool HasOperationOnDate(DateTime date, OperationType? type = null) =>
        _operations.Exists(op => op.Date.Date == date.Date && (type == null || op.Type == type));

    public bool IsDueForDisposalByDate(DateTime cutoffDate) =>
        DisposalDate.HasValue && DisposalDate.Value.Date <= cutoffDate.Date;

    private void ValidateOperationQuantity(decimal quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Количество должно быть больше нуля");
    }

    private void EnsureSufficientStock(decimal quantity, string operationName)
    {
        if (quantity > _currentStock)
            throw new InvalidOperationException(
                $"Недостаточно товара для {operationName}. Доступно: {_currentStock} {Unit}, запрошено: {quantity}");
    }
}
