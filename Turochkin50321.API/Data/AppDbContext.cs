using Microsoft.EntityFrameworkCore;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    public DbSet<Turochkin50321.Domain.Entities.Category> Categories { get; set; }

    public DbSet<EquipmentModel> XRays { get; set; }

    public DbSet<Turochkin50321.Domain.Entities.Manufacturer> Manufacturers { get; set; }

    public DbSet<Equipment> Equipments { get; set; }

    public DbSet<EquipmentStatus> EquipmentStatuses { get; set; }

    public DbSet<LifecycleEvent> LifecycleEvents { get; set; }

    public DbSet<MaintenanceRecord> MaintenanceRecords { get; set; }

    public DbSet<RepairRecord> RepairRecords { get; set; }

    public DbSet<EquipmentRequest> EquipmentRequests { get; set; }

    public DbSet<EquipmentRequestItem> EquipmentRequestItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Нельзя удалить модель оборудования,
        // если существуют конкретные аппараты этой модели
        modelBuilder.Entity<Equipment>()
            .HasOne(e => e.EquipmentModel)
            .WithMany()
            .HasForeignKey(e => e.EquipmentModelId)
            .OnDelete(DeleteBehavior.Restrict);

        // Нельзя удалить статус,
        // если он используется хотя бы одним аппаратом
        modelBuilder.Entity<Equipment>()
            .HasOne(e => e.EquipmentStatus)
            .WithMany()
            .HasForeignKey(e => e.EquipmentStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Equipment>()
        .HasIndex(e => e.SerialNumber)
        .IsUnique();

        modelBuilder.Entity<Equipment>()
            .HasIndex(e => e.InventoryNumber)
            .IsUnique();

        modelBuilder.Entity<LifecycleEvent>()
            .HasOne(e => e.Equipment)
            .WithMany()
            .HasForeignKey(e => e.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LifecycleEvent>()
            .HasOne(e => e.EquipmentStatus)
            .WithMany()
            .HasForeignKey(e => e.EquipmentStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaintenanceRecord>()
            .HasOne(m => m.Equipment)
            .WithMany()
            .HasForeignKey(m => m.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairRecord>()
            .HasOne(r => r.Equipment)
            .WithMany()
            .HasForeignKey(r => r.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairRecord>()
            .HasOne(r => r.PreviousEquipmentStatus)
            .WithMany()
            .HasForeignKey(r => r.PreviousEquipmentStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EquipmentRequestItem>()
            .HasOne(i => i.EquipmentRequest)
            .WithMany(r => r.Items)
            .HasForeignKey(i => i.EquipmentRequestId)
            .OnDelete(DeleteBehavior.Cascade);
    }

}
