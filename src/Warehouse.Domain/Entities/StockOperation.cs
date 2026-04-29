using System;
using System.Text.Json.Serialization;

namespace Warehouse.Domain.Entities;

/// <summary>
/// Сущность "Операция со складом" - часть агрегата WarehouseItem.
/// </summary>
public sealed class StockOperation
{
    [JsonConstructor]
    private StockOperation(Guid id, Guid warehouseItemId, OperationType type, DateTime date, decimal quantity, string? note, string? reason)
    {
        Id = id;
        WarehouseItemId = warehouseItemId;
        Type = type;
        Date = date;
        Quantity = quantity;
        Note = note;
        Reason = reason;
    }

    public Guid Id { get; }
    public Guid WarehouseItemId { get; }
    public OperationType Type { get; }
    public DateTime Date { get; }
    public decimal Quantity { get; }
    public string? Note { get; }
    public string? Reason { get; }

    public static StockOperation CreateReceipt(Guid itemId, DateTime date, decimal quantity, string? note) =>
        new(Guid.NewGuid(), itemId, OperationType.Receipt, date, quantity, note, null);

    public static StockOperation CreateShipment(Guid itemId, DateTime date, decimal quantity, string? note) =>
        new(Guid.NewGuid(), itemId, OperationType.Shipment, date, quantity, note, null);

    public static StockOperation CreateDisposal(Guid itemId, DateTime date, decimal quantity, string reason) =>
        new(Guid.NewGuid(), itemId, OperationType.Disposal, date, quantity, null, reason);

    /// <summary>
    /// Возвращает влияние операции на остаток товара.
    /// </summary>
    public decimal GetStockImpact() => Type switch
    {
        OperationType.Receipt => Quantity,
        OperationType.Shipment => -Quantity,
        OperationType.Disposal => -Quantity,
        _ => 0
    };
}

/// <summary>
/// Тип операции со складом.
/// </summary>
public enum OperationType
{
    Receipt,
    Shipment,
    Disposal
}
