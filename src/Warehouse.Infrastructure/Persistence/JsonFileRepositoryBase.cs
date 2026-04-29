using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Warehouse.Infrastructure.Persistence;

public abstract class JsonFileRepositoryBase<TEntity> where TEntity : class
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private readonly JsonSerializerOptions _jsonOptions;

    protected JsonFileRepositoryBase(string fileName)
    {
        _filePath = Path.Combine(AppContext.BaseDirectory, "data", fileName);
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            IncludeFields = true,
            AllowTrailingCommas = true
        };
    }

    protected async Task<List<TEntity>> LoadAllAsync(CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            if (!File.Exists(_filePath))
                return new List<TEntity>();

            var json = await File.ReadAllTextAsync(_filePath, ct);
            return JsonSerializer.Deserialize<List<TEntity>>(json, _jsonOptions)
                ?? new List<TEntity>();
        }
        finally
        {
            _lock.Release();
        }
    }

    protected async Task SaveAllAsync(List<TEntity> entities, CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var json = JsonSerializer.Serialize(entities, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json, ct);
        }
        finally
        {
            _lock.Release();
        }
    }
}
