using System;
using System.Collections.Generic;
using AssessmentWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AssessmentWebAPI.Infrastructure;

public partial class MasterContext : DbContext
{
    public MasterContext()
    {
    }

    public MasterContext(DbContextOptions<MasterContext> options)
        : base(options)
    {
    }

    public virtual DbSet<PurchaseDetailItem> PurchaseDetailItems { get; set; }
    
    public virtual DbSet<PurchaseDetailItemWithLineNumbers> PurchaseDetailItemsWithLineNumbers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PurchaseDetailItem>(entity =>
        {
            entity.HasKey(e => e.PurchaseDetailItemAutoId);

            entity.ToTable("PurchaseDetailItem");

            entity.Property(e => e.ItemDescription)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.ItemName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedByUser)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedDateTime).HasColumnType("datetime");
            entity.Property(e => e.PurchaseOrderNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PurchasePrice).HasColumnType("decimal(10, 2)");
        });
        modelBuilder.Entity<PurchaseDetailItemWithLineNumbers>(entity =>
        {
            entity.Property(e => e.PurchasePrice).HasColumnType("decimal(10, 2)");
            entity.HasNoKey();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
