using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Warehouse.Domain.ValueObjects;

public sealed class UnitOfMeasureJsonConverter : JsonConverter<UnitOfMeasure>
{
    public override UnitOfMeasure? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var code = reader.GetString();
        return string.IsNullOrEmpty(code) ? null : UnitOfMeasure.Parse(code);
    }

    public override void Write(Utf8JsonWriter writer, UnitOfMeasure value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value?.ToString());
}
