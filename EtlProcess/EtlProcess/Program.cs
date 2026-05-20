// Program.cs
using EtlProcess.Data;
using EtlProcess.Services;
using Microsoft.Extensions.DependencyInjection;

// DI-контейнер (как в реальном приложении)
var services = new ServiceCollection();

services.AddDbContext <ShopDbContext> (ServiceLifetime.Scoped);
services.AddScoped<ClickHouseRepository> (_ =>
    new ClickHouseRepository("Host=localhost;Port=8123;Database=default"));
services.AddScoped<EtlPipeline>();

var provider = services.BuildServiceProvider();

// Запуск с прогрессом
var progress = new Progress<string>(Console.WriteLine);

using var scope = provider.CreateScope();
var pipeline = scope.ServiceProvider.GetRequiredService<EtlPipeline>();

// Варианты запуска:
await pipeline.RunAsync(progress: progress);                          // всё
                                                                      // await pipeline.RunAsync(fromDate: DateTime.Now.AddDays(-7), progress: progress);  // за неделю
                                                                      // await pipeline.RunAsync(minAmount: 500, progress: progress);                       // от 500$