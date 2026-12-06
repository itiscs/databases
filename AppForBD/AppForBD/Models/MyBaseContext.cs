using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AppForBD.Models;

public partial class MyBaseContext : DbContext
{
    public MyBaseContext()
    {
    }

    public MyBaseContext(DbContextOptions<MyBaseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrdersNoKzn> OrdersNoKzns { get; set; }

    public virtual DbSet<OrdersView> OrdersViews { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(local)\\sqlexpress;Database=myBase;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Cyrillic_General_CS_AI");

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Customer__3213E83F2FE2540C");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("address");
            entity.Property(e => e.City)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("city");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Phone)
                .HasColumnType("decimal(10, 0)")
                .HasColumnName("phone");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("amount");
            entity.Property(e => e.Count)
                .HasDefaultValue(0)
                .HasColumnName("count");
            entity.Property(e => e.IdCust).HasColumnName("id_cust");
            entity.Property(e => e.IdProd).HasColumnName("id_prod");
            entity.Property(e => e.Orderdate)
                .HasColumnType("datetime")
                .HasColumnName("orderdate");

            entity.HasOne(d => d.IdCustNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdCust)
                .HasConstraintName("fk_Ord_Cust");

            entity.HasOne(d => d.IdProdNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdProd)
                .HasConstraintName("fk_Ord_Prod");
        });

        modelBuilder.Entity<OrdersNoKzn>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("OrdersNoKzn");

            entity.Property(e => e.Amount)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("amount");
            entity.Property(e => e.Count).HasColumnName("count");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.IdCust).HasColumnName("id_cust");
            entity.Property(e => e.IdProd).HasColumnName("id_prod");
            entity.Property(e => e.Orderdate)
                .HasColumnType("datetime")
                .HasColumnName("orderdate");
        });

        modelBuilder.Entity<OrdersView>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("OrdersView");

            entity.Property(e => e.Address)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("address");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("amount");
            entity.Property(e => e.City)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("city");
            entity.Property(e => e.Cname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("cname");
            entity.Property(e => e.Count).HasColumnName("count");
            entity.Property(e => e.CountPrice)
                .HasColumnType("decimal(25, 2)")
                .HasColumnName("count_price");
            entity.Property(e => e.EdIzm)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("ed_izm");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Orderdate)
                .HasColumnType("datetime")
                .HasColumnName("orderdate");
            entity.Property(e => e.Pcount).HasColumnName("pcount");
            entity.Property(e => e.Phone)
                .HasColumnType("decimal(10, 0)")
                .HasColumnName("phone");
            entity.Property(e => e.Pname)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("pname");
            entity.Property(e => e.Price)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("price");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Count)
                .HasDefaultValue(0)
                .HasColumnName("count");
            entity.Property(e => e.EdIzm)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("ed_izm");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(14, 2)")
                .HasColumnName("price");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
