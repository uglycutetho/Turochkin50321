using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Controllers;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.Tests;

public class MaintenanceRecordsControllerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _options;

    public MaintenanceRecordsControllerTests()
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

        context.Manufacturers.Add(new Manufacturer
        {
            Id = 1,
            Name = "Manufacturer"
        });

        context.XRays.Add(new EquipmentModel
        {
            Id = 1,
            Name = "Model",
            Description = "Description",
            Power = 50,
            CategoryId = 1,
            ManufacturerId = 1
        });

        context.EquipmentStatuses.AddRange(
            new EquipmentStatus { Id = 1, Name = "В эксплуатации", IsActive = true },
            new EquipmentStatus { Id = 2, Name = "Списано", IsActive = true });

        context.Equipments.AddRange(
            new Equipment
            {
                Id = 1,
                EquipmentModelId = 1,
                EquipmentStatusId = 1,
                SerialNumber = "SN-WORK",
                InventoryNumber = "INV-001"
            },
            new Equipment
            {
                Id = 2,
                EquipmentModelId = 1,
                EquipmentStatusId = 2,
                SerialNumber = "SN-OFF",
                InventoryNumber = "INV-002"
            });

        context.SaveChanges();
    }

    [Fact]
    public async Task PostMaintenanceRecord_WithValidData_SavesRecordAndLifecycleEvent()
    {
        using var context = CreateContext();
        var controller = new MaintenanceRecordsController(context);

        var maintenanceDate = DateTime.Today;
        var nextDate = maintenanceDate.AddMonths(6);

        var record = new MaintenanceRecord
        {
            EquipmentId = 1,
            MaintenanceDate = maintenanceDate,
            MaintenanceType = "Полугодовое",
            Description = "Проверка узлов и соединений",
            Result = "Исправно",
            NextMaintenanceDate = nextDate,
            Technician = "Инженер"
        };

        var response = await controller.PostMaintenanceRecord(record);

        var created = Assert.IsType<CreatedAtActionResult>(response.Result);
        var saved = Assert.IsType<MaintenanceRecord>(created.Value);

        Assert.True(saved.Id > 0);
        Assert.Equal(nextDate, saved.NextMaintenanceDate);

        var lifecycleEvent = await context.LifecycleEvents
            .SingleAsync(e => e.EquipmentId == 1 && e.EventType == "Техническое обслуживание");

        Assert.Equal(maintenanceDate, lifecycleEvent.EventDate);
        Assert.Equal(1, lifecycleEvent.EquipmentStatusId);
        Assert.Contains("Полугодовое", lifecycleEvent.Description);
        Assert.Contains("Исправно", lifecycleEvent.Description);
    }

    [Fact]
    public async Task PostMaintenanceRecord_ForDecommissionedEquipment_ReturnsBadRequest()
    {
        using var context = CreateContext();
        var controller = new MaintenanceRecordsController(context);

        var record = new MaintenanceRecord
        {
            EquipmentId = 2,
            MaintenanceDate = DateTime.Today,
            MaintenanceType = "Плановое",
            Description = "Проверка",
            Result = "Исправно"
        };

        var response = await controller.PostMaintenanceRecord(record);

        Assert.IsType<BadRequestObjectResult>(response.Result);
        Assert.False(await context.MaintenanceRecords.AnyAsync());
    }

    [Fact]
    public async Task PutMaintenanceRecord_UpdatesNextDateAndLifecycleEvent()
    {
        using var context = CreateContext();

        var oldDate = DateTime.Today.AddDays(-10);
        var record = new MaintenanceRecord
        {
            Id = 1,
            EquipmentId = 1,
            MaintenanceDate = oldDate,
            MaintenanceType = "Плановое",
            Description = "Старая проверка",
            Result = "Исправно"
        };

        context.MaintenanceRecords.Add(record);
        context.LifecycleEvents.Add(new LifecycleEvent
        {
            Id = 1,
            EquipmentId = 1,
            EventDate = oldDate,
            EventType = "Техническое обслуживание",
            Description = "Старая проверка",
            EquipmentStatusId = 1
        });
        await context.SaveChangesAsync();

        var newDate = DateTime.Today;
        var nextDate = newDate.AddMonths(6);
        var update = new MaintenanceRecord
        {
            Id = 1,
            EquipmentId = 1,
            MaintenanceDate = newDate,
            MaintenanceType = "Полугодовое",
            Description = "Обновлённая проверка",
            Result = "Исправно",
            NextMaintenanceDate = nextDate,
            Technician = "Специалист"
        };

        var controller = new MaintenanceRecordsController(context);

        var result = await controller.PutMaintenanceRecord(1, update);

        Assert.IsType<NoContentResult>(result);

        var saved = await context.MaintenanceRecords.SingleAsync(m => m.Id == 1);
        Assert.Equal(nextDate, saved.NextMaintenanceDate);
        Assert.Equal("Полугодовое", saved.MaintenanceType);

        var lifecycleEvent = await context.LifecycleEvents
            .SingleAsync(e => e.Id == 1);

        Assert.Equal(newDate, lifecycleEvent.EventDate);
        Assert.Contains("Обновлённая проверка", lifecycleEvent.Description);
    }

    [Fact]
    public async Task DeleteMaintenanceRecord_RemovesRecordAndItsLifecycleEvent()
    {
        using var context = CreateContext();

        var date = DateTime.Today.AddDays(-5);

        context.MaintenanceRecords.Add(new MaintenanceRecord
        {
            Id = 1,
            EquipmentId = 1,
            MaintenanceDate = date,
            MaintenanceType = "Плановое",
            Description = "Проверка",
            Result = "Исправно"
        });

        context.LifecycleEvents.Add(new LifecycleEvent
        {
            Id = 1,
            EquipmentId = 1,
            EventDate = date,
            EventType = "Техническое обслуживание",
            Description = "Проверка",
            EquipmentStatusId = 1
        });

        await context.SaveChangesAsync();

        var controller = new MaintenanceRecordsController(context);

        var result = await controller.DeleteMaintenanceRecord(1);

        Assert.IsType<NoContentResult>(result);
        Assert.False(await context.MaintenanceRecords.AnyAsync(m => m.Id == 1));
        Assert.False(await context.LifecycleEvents.AnyAsync(e => e.Id == 1));
    }

    [Fact]
    public async Task GetMaintenanceRecordsByEquipment_WhenEquipmentMissing_ReturnsNotFound()
    {
        using var context = CreateContext();
        var controller = new MaintenanceRecordsController(context);

        var response = await controller.GetMaintenanceRecordsByEquipment(999);

        Assert.IsType<NotFoundObjectResult>(response.Result);
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
