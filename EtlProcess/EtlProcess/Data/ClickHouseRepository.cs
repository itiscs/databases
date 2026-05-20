using ClickHouse.Client.ADO;
// Data/ClickHouseRepository.cs
using Dapper;
using EtlProcess.Models;
using System.Collections;

namespace EtlProcess.Data
{
    
    public class ClickHouseRepository : IAsyncDisposable, IDisposable
    {
        private readonly ClickHouseConnection _connection;
        private bool _disposed;

        public ClickHouseRepository(string connectionString)
        {
            _connection = new ClickHouseConnection(connectionString);
        }

        public async Task EnsureTableExistsAsync()
        {
            var sql = @"
            CREATE TABLE IF NOT EXISTS sales (
                id Int32,
                product LowCardinality(String),
                category LowCardinality(String),
                amount Decimal(10,2),
                city LowCardinality(String),
                sale_date DateTime,
                amount_category LowCardinality(String)
            ) ENGINE = MergeTree()
            ORDER BY (toDate(sale_date), city, id)";

            await _connection.ExecuteAsync(sql);
        }

        public async Task BulkInsertAsync(IEnumerable<ChSale> sales)
        {
            // ClickHouse.Client поддерживает bulk insert через параметры
            using var bulk = new ClickHouse.Client.Copy.ClickHouseBulkCopy(_connection)
            {
                DestinationTableName = "sales",
                BatchSize = 1000,
                MaxDegreeOfParallelism = 4
            };

            await bulk.InitAsync();

            var rows = sales.Select(s => new object[]
        {
            (int)s.Id,                                    // Int32
            (string)s.Product!,                           // String
            (string)s.Category!,                          // String
            (decimal)s.Amount,                            // Decimal(10,2)
            (string)s.City!,                              // String
            (DateTime)s.SaleDate,                         // DateTime
            (string)s.AmountCategory                      // String
        });

            await bulk.WriteToServerAsync(rows);
        }

        public async Task InsertViaValuesAsync(IEnumerable<ChSale> sales)
        {
            // Пакетная вставка через SQL INSERT VALUES
            // Более стабильно, но медленнее для миллионов строк

            const int batchSize = 1000;
            var batches = sales.Chunk(batchSize);

            foreach (var batch in batches)
            {
                var values = batch.Select(s =>
                    $"({s.Id}, '{Escape(s.Product)}', '{Escape(s.Category)}', " +
                    $"{ToDecimal(s.Amount)}, '{Escape(s.City)}', " +
                    $"'{s.SaleDate:yyyy-MM-dd HH:mm:ss}', '{Escape(s.AmountCategory)}')");

                var sql = $@"
            INSERT INTO sales (id, product, category, amount, city, sale_date, amount_category)
            VALUES {string.Join(", ", values)}";

                using var cmd = _connection.CreateCommand();
                cmd.CommandText = sql;
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private static string Escape(string? s) => s?.Replace("'", "''") ?? string.Empty;

        private static string ToDecimal(decimal d) =>
            d.ToString(System.Globalization.CultureInfo.InvariantCulture);

        public async Task<long> GetCountAsync()
        {
            var result = await _connection.ExecuteScalarAsync<long>("SELECT count() FROM sales");
            return result;
        }

        // IAsyncDisposable — основной
        public async ValueTask DisposeAsync()
        {
            if (!_disposed)
            {
                await _connection.DisposeAsync();
                _disposed = true;
            }
        }

        // IDisposable — fallback для using без await
        public void Dispose()
        {
            if (!_disposed)
            {
                _connection.Dispose();
                _disposed = true;
            }
        }
    }
}
