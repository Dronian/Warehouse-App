using System;
using System.Text.Json.Serialization;

namespace Warehouse.Domain.ValueObjects;

[JsonConverter(typeof(UnitOfMeasureJsonConverter))]
public sealed class UnitOfMeasure : IEquatable<UnitOfMeasure>
{
    private static readonly string[] ValidUnits = { "шт", "кг", "л", "м", "уп", "кор" };
    
    public string Code { get; }

    private UnitOfMeasure(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Код единицы измерения не может быть пустым");
        
        var normalized = code.Trim().ToLowerInvariant();
        if (Array.IndexOf(ValidUnits, normalized) < 0)
            throw new ArgumentException($"Недопустимая единица измерения: {code}. Разрешены: {string.Join(", ", ValidUnits)}");
        
        Code = normalized;
    }

    public static UnitOfMeasure Parse(string code) => new(code);
    
    public static UnitOfMeasure Pieces => new("шт");
    public static UnitOfMeasure Kilograms => new("кг");
    public static UnitOfMeasure Liters => new("л");

    public override string ToString() => Code;

    public bool Equals(UnitOfMeasure? other) => 
        other != null && Code.Equals(other.Code, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => Equals(obj as UnitOfMeasure);

    public override int GetHashCode() => Code.ToLowerInvariant().GetHashCode();

    public static bool operator ==(UnitOfMeasure? left, UnitOfMeasure? right) => Equals(left, right);
    public static bool operator !=(UnitOfMeasure? left, UnitOfMeasure? right) => !(left == right);
}
