using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Controllers;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.Tests;

public class DashboardControllerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _options;

    public DashboardControllerTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = CreateContext();
        context.Database.EnsureCreated();
        SeedData(context);
    }

    private AppDbContext CreateContext() => new(_options);

    private static void SeedData(AppDbContext context)
    {
        context.Categories.Add(new Category
        {
            Id = 1,
            Name = "Стационарные",
            NormalizedName = "stationary"
        });

        context.Manufacturers.AddRange(
            new Manufacturer { Id = 1, Name = "Manufacturer A" },
            new Manufacturer { Id = 2, Name = "Manufacturer B" });

        context.XRays.AddRange(
            new EquipmentModel
            {
                Id = 1,
                Name = "Model A",
                Description = "Description A",
                Power = 50,
                CategoryId = 1,
                ManufacturerId = 1
            },
            new EquipmentModel
            {
                Id = 2,
                Name = "Model B",
                Description = "Description B",
                Power = 60,
                CategoryId = 1,
                ManufacturerId = 2
            });

        context.EquipmentStatuses.AddRange(
            new EquipmentStatus { Id = 1, Name = "В эксплуатации", IsActive = true },
            new EquipmentStatus { Id = 2, Name = "В ремонте", IsActive = true },
            new EquipmentStatus { Id = 3, Name = "Списано", IsActive = true });

        context.Equipments.AddRange(
            new Equipment
            {
                Id = 1,
                EquipmentModelId = 1,
                EquipmentStatusId = 1,
                SerialNumber = "SN-1",
                InventoryNumber = "INV-1"
            },
            new Equipment
            {
                Id = 2,
                EquipmentModelId = 1,
                EquipmentStatusId = 2,
                SerialNumber = "SN-2",
                InventoryNumber = "INV-2"
            },
            new Equipment
            {
                Id = 3,
                EquipmentModelId = 2,
                EquipmentStatusId = 3,
                SerialNumber = "SN-3",
                InventoryNumber = "INV-3"
            });

        context.MaintenanceRecords.AddRange(
            new MaintenanceRecord
            {
                Id = 1,
                EquipmentId = 1,
                MaintenanceDate = DateTime.Today.AddMonths(-6),
                MaintenanceType = "Полугодовое",
                Description = "ТО 1",
                Result = "Исправно",
                NextMaintenanceDate = DateTime.Today.AddDays(10)
            },
            new MaintenanceRecord
            {
                Id = 2,
                EquipmentId = 1,
                MaintenanceDate = DateTime.Today.AddMonths(-5),
                MaintenanceType = "Плановое",
                Description = "ТО 2",
                Result = "Исправно",
                NextMaintenanceDate = DateTime.Today.AddDays(2)
            },
            new MaintenanceRecord
            {
                Id = 3,
                EquipmentId = 2,
                MaintenanceDate = DateTime.Today.AddMonths(-4),
                MaintenanceType = "Плановое",
                Description = "ТО 3",
                Result = "Исправно",
                NextMaintenanceDate = DateTime.Today.AddDays(5)
            },
            new MaintenanceRecord
            {
                Id = 4,
                EquipmentId = 3,
                MaintenanceDate = DateTime.Today.AddMonths(-8),
                MaintenanceType = "Плановое",
                Description = "Старое ТО",
                Result = "Исправно",
                NextMaintenanceDate = DateTime.Today.AddDays(-1)
            });

        context.RepairRecords.Add(new RepairRecord
        {
            Id = 1,
            EquipmentId = 2,
            RepairDate = DateTime.Today.AddDays(-1),
            RepairType = "Текущий",
            Description = "Неисправность",
            Result = "В процессе",
            PreviousEquipmentStatusId = 1,
            Technician = "Инженер"
        });

        context.SaveChanges();
    }

    [Fact]
    public async Task GetDashboard_ReturnsCorrectSummaryAndNearestMaintenancePerEquipment()
    {
        using var context = CreateContext();
        var controller = new DashboardController(context);

        var response = await controller.GetDashboard();

        Assert.NotNull(response.Value);
        var dashboard = response.Value!;

        Assert.Equal(3, dashboard.TotalEquipment);
        Assert.Equal(1, dashboard.OperatingEquipment);
        Assert.Equal(1, dashboard.RepairEquipment);
        Assert.Equal(1, dashboard.DecommissionedEquipment);

        Assert.Equal(2, dashboard.UpcomingMaintenance.Count);
        Assert.Equal(1, dashboard.UpcomingMaintenance[0].EquipmentId);
        Assert.Equal(DateTime.Today.AddDays(2), dashboard.UpcomingMaintenance[0].NextMaintenanceDate);
        Assert.Equal(2, dashboard.UpcomingMaintenance[1].EquipmentId);
        Assert.Equal(DateTime.Today.AddDays(5), dashboard.UpcomingMaintenance[1].NextMaintenanceDate);

        Assert.Single(dashboard.ActiveRepairs);
        Assert.Equal(2, dashboard.ActiveRepairs[0].EquipmentId);

        Assert.Contains(dashboard.EquipmentByStatus, x => x.Name == "В эксплуатации" && x.Count == 1);
        Assert.Contains(dashboard.EquipmentByStatus, x => x.Name == "В ремонте" && x.Count == 1);
        Assert.Contains(dashboard.EquipmentByStatus, x => x.Name == "Списано" && x.Count == 1);

        Assert.Contains(dashboard.EquipmentByManufacturer, x => x.Name == "Manufacturer A" && x.Count == 2);
        Assert.Contains(dashboard.EquipmentByManufacturer, x => x.Name == "Manufacturer B" && x.Count == 1);
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
