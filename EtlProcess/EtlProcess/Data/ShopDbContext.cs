using EtlProcess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection.Emit;


namespace EtlProcess.Data
{
    // Data/ShopDbContext.cs
    
    public class ShopDbContext : DbContext
    {
        public DbSet<PgSale> Sales { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseNpgsql(
                "Host=localhost;Port=5433;Database=lections;Username=postgres;Password=1",
                npgsql => npgsql.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorCodesToAdd: null)
            );

            // Для отладки
            options.LogTo(Console.WriteLine, LogLevel.Information);
        }

        protected override void OnModelCreating(ModelBuilder model)
        {
            model.Entity<PgSale>(entity =>
            {
                entity.ToTable("sales");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Product).HasColumnName("product");
                entity.Property(e => e.Category).HasColumnName("category");
                entity.Property(e => e.Amount).HasColumnName("amount");
                entity.Property(e => e.City).HasColumnName("city");
                entity.Property(e => e.SaleDate).HasColumnName("sale_date");
            });
        }
    }
}
