using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Controllers;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.Tests;

public class EquipmentsControllerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _options;

    public EquipmentsControllerTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = CreateContext();
        context.Database.EnsureCreated();
        SeedReferenceData(context);
    }

    private AppDbContext CreateContext() => new(_options);

    private static void SeedReferenceData(AppDbContext context)
    {
        context.Categories.AddRange(
            new Category { Id = 1, Name = "Стационарные", NormalizedName = "stationary" },
            new Category { Id = 2, Name = "Мобильные", NormalizedName = "mobile" });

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
                Power = 40,
                CategoryId = 2,
                ManufacturerId = 2
            });

        context.EquipmentStatuses.AddRange(
            new EquipmentStatus { Id = 1, Name = "В эксплуатации", IsActive = true },
            new EquipmentStatus { Id = 2, Name = "В ремонте", IsActive = true },
            new EquipmentStatus { Id = 3, Name = "Списано", IsActive = true },
            new EquipmentStatus { Id = 4, Name = "Неактивный тестовый", IsActive = false });

        context.Equipments.Add(new Equipment
        {
            Id = 1,
            EquipmentModelId = 1,
            EquipmentStatusId = 1,
            SerialNumber = "SN-EXIST",
            InventoryNumber = "INV-TEST-0001",
            Location = "Кабинет 1"
        });

        context.SaveChanges();
    }

    [Fact]
    public async Task PostEquipment_WithValidData_CreatesInventoryNumberAndRegistrationEvent()
    {
        using var context = CreateContext();
        var controller = new EquipmentsController(context);

        var equipment = new Equipment
        {
            EquipmentModelId = 1,
            EquipmentStatusId = 1,
            SerialNumber = "SN-NEW",
            Location = "Кабинет 2"
        };

        var response = await controller.PostEquipment(equipment);

        var created = Assert.IsType<CreatedAtActionResult>(response.Result);
        var saved = Assert.IsType<Equipment>(created.Value);

        Assert.True(saved.Id > 0);
        Assert.Equal($"INV-{DateTime.Now.Year}-{saved.Id:D4}", saved.InventoryNumber);

        var lifecycleEvent = await context.LifecycleEvents
            .SingleAsync(e => e.EquipmentId == saved.Id && e.EventType == "Регистрация");

        Assert.Equal(saved.EquipmentStatusId, lifecycleEvent.EquipmentStatusId);
        Assert.Contains(saved.InventoryNumber!, lifecycleEvent.Description);
    }

    [Fact]
    public async Task PostEquipment_WithDuplicateSerialNumber_ReturnsConflict()
    {
        using var context = CreateContext();
        var controller = new EquipmentsController(context);

        var duplicate = new Equipment
        {
            EquipmentModelId = 1,
            EquipmentStatusId = 1,
            SerialNumber = "SN-EXIST"
        };

        var response = await controller.PostEquipment(duplicate);

        Assert.IsType<ConflictObjectResult>(response.Result);
    }

    [Fact]
    public async Task PostEquipment_WithUnknownModel_ReturnsBadRequest()
    {
        using var context = CreateContext();
        var controller = new EquipmentsController(context);

        var equipment = new Equipment
        {
            EquipmentModelId = 999,
            EquipmentStatusId = 1,
            SerialNumber = "SN-UNKNOWN-MODEL"
        };

        var response = await controller.PostEquipment(equipment);

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }

    [Fact]
    public async Task PutEquipment_WhenStatusChanges_PreservesInventoryNumberAndCreatesLifecycleEvent()
    {
        using var context = CreateContext();
        var controller = new EquipmentsController(context);

        var update = new Equipment
        {
            Id = 1,
            EquipmentModelId = 1,
            EquipmentStatusId = 2,
            SerialNumber = "SN-EXIST",
            InventoryNumber = "SHOULD-NOT-BE-USED",
            Location = "Сервисная зона"
        };

        var result = await controller.PutEquipment(1, update);

        Assert.IsType<NoContentResult>(result);

        var saved = await context.Equipments.SingleAsync(e => e.Id == 1);
        Assert.Equal(2, saved.EquipmentStatusId);
        Assert.Equal("INV-TEST-0001", saved.InventoryNumber);
        Assert.Equal("Сервисная зона", saved.Location);

        var lifecycleEvent = await context.LifecycleEvents
            .SingleAsync(e => e.EquipmentId == 1 && e.EventType == "Изменение статуса");

        Assert.Equal(2, lifecycleEvent.EquipmentStatusId);
        Assert.Contains("В эксплуатации", lifecycleEvent.Description);
        Assert.Contains("В ремонте", lifecycleEvent.Description);
    }

    [Fact]
    public async Task DecommissionEquipment_ChangesStatusAndCreatesLifecycleEvent()
    {
        using var context = CreateContext();
        var controller = new EquipmentsController(context);

        var result = await controller.DecommissionEquipment(1);

        Assert.IsType<NoContentResult>(result);

        var equipment = await context.Equipments.SingleAsync(e => e.Id == 1);
        Assert.Equal(3, equipment.EquipmentStatusId);

        var lifecycleEvent = await context.LifecycleEvents
            .SingleAsync(e => e.EquipmentId == 1 && e.EventType == "Списание");

        Assert.Equal(3, lifecycleEvent.EquipmentStatusId);
    }

    [Fact]
    public async Task DeleteEquipment_WithMaintenanceHistory_ReturnsConflict()
    {
        using var context = CreateContext();

        context.MaintenanceRecords.Add(new MaintenanceRecord
        {
            EquipmentId = 1,
            MaintenanceDate = DateTime.Today.AddDays(-1),
            MaintenanceType = "Плановое",
            Description = "Проверка",
            Result = "Исправно"
        });
        await context.SaveChangesAsync();

        var controller = new EquipmentsController(context);

        var result = await controller.DeleteEquipment(1);

        Assert.IsType<ConflictObjectResult>(result);
        Assert.True(await context.Equipments.AnyAsync(e => e.Id == 1));
    }

    [Fact]
    public async Task GetEquipments_WithFilters_ReturnsOnlyMatchingEquipment()
    {
        using var context = CreateContext();

        context.Equipments.Add(new Equipment
        {
            Id = 2,
            EquipmentModelId = 2,
            EquipmentStatusId = 2,
            SerialNumber = "SN-MOBILE",
            InventoryNumber = "INV-TEST-0002"
        });
        await context.SaveChangesAsync();

        var controller = new EquipmentsController(context);

        var response = await controller.GetEquipments(
            search: null,
            statusId: 1,
            manufacturerId: 1,
            categoryId: 1,
            pageNo: 1,
            pageSize: 10);

        Assert.NotNull(response.Value);
        var items = response.Value!.Data.Items;

        Assert.Single(items);
        Assert.Equal(1, items[0].Id);
        Assert.Equal("Model A", items[0].EquipmentModel?.Name);
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
