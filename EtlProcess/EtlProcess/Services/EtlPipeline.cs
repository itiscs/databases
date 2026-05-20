// Services/EtlPipeline.cs
using EtlProcess.Data;
using EtlProcess.Models;
using Microsoft.EntityFrameworkCore;

namespace EtlProcess.Services;

public class EtlPipeline
{
    private readonly ShopDbContext _pgContext;
    private readonly ClickHouseRepository _chRepo;

    public EtlPipeline(ShopDbContext pgContext, ClickHouseRepository chRepo)
    {
        _pgContext = pgContext;
        _chRepo = chRepo;
    }

    // EtlPipeline.cs — разделяем запрос и трансформацию

    public async Task RunAsync(IProgress<string>? progress = null)
    {
        progress?.Report("=== ETL СТАРТ ===");

        await _chRepo.EnsureTableExistsAsync();
        progress?.Report("ClickHouse: таблица готова");

        // === EXTRACT: грузим сырые данные из PostgreSQL ===
        var rawSales = await _pgContext.Sales
            .AsNoTracking()
            .ToListAsync();  // ← материализуем здесь, switch работает в памяти

        progress?.Report($"PostgreSQL: извлечено {rawSales.Count} записей");

        if (rawSales.Count == 0) return;

        // === TRANSFORM: в памяти, после ToListAsync() ===
        var chSales = rawSales
            .Select(s => new ChSale
            {
                Id = s.Id,
                Product = s.Product.Trim().ToLowerInvariant(),
                Category = s.Category,
                Amount = s.Amount,
                City = s.City.Trim(),
                SaleDate = s.SaleDate,
                AmountCategory = s.Amount switch  // ← теперь работает!
                {
                    < 500m => "low",
                    < 2000m => "medium",
                    _ => "high"
                }
            })
            .ToList();

        progress?.Report($"Трансформировано: {chSales.Count} записей");

        // === LOAD ===
        await _chRepo.InsertViaValuesAsync(chSales);

        var count = await _chRepo.GetCountAsync();
        progress?.Report($"ClickHouse: всего в таблице {count}");

        progress?.Report("=== ETL УСПЕШНО ===");
    }
}
