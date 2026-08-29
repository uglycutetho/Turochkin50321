using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Controllers;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.Tests;

public class RepairRecordsControllerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _options;

    public RepairRecordsControllerTests()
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
            new EquipmentStatus { Id = 2, Name = "В ремонте", IsActive = true },
            new EquipmentStatus { Id = 3, Name = "Списано", IsActive = true });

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
                EquipmentStatusId = 3,
                SerialNumber = "SN-OFF",
                InventoryNumber = "INV-002"
            });

        context.SaveChanges();
    }

    [Fact]
    public async Task PostRepairRecord_WhenRepairStarts_ChangesStatusAndCreatesLifecycleEvents()
    {
        using var context = CreateContext();
        var controller = new RepairRecordsController(context);

        var record = new RepairRecord
        {
            EquipmentId = 1,
            RepairDate = DateTime.Today,
            RepairType = "Текущий",
            Description = "Неисправность привода",
            Result = "В процессе",
            Technician = "Инженер"
        };

        var response = await controller.PostRepairRecord(record);

        var created = Assert.IsType<CreatedAtActionResult>(response.Result);
        var saved = Assert.IsType<RepairRecord>(created.Value);

        Assert.Equal(1, saved.PreviousEquipmentStatusId);

        var equipment = await context.Equipments.SingleAsync(e => e.Id == 1);
        Assert.Equal(2, equipment.EquipmentStatusId);

        Assert.True(await context.LifecycleEvents.AnyAsync(e =>
            e.EquipmentId == 1 &&
            e.EventType == "Изменение статуса" &&
            e.EquipmentStatusId == 2));

        Assert.True(await context.LifecycleEvents.AnyAsync(e =>
            e.EquipmentId == 1 &&
            e.EventType == "Ремонт" &&
            e.EquipmentStatusId == 2));
    }

    [Fact]
    public async Task PostRepairRecord_WhenActiveRepairAlreadyExists_ReturnsConflict()
    {
        using var context = CreateContext();

        context.RepairRecords.Add(new RepairRecord
        {
            Id = 1,
            EquipmentId = 1,
            RepairDate = DateTime.Today.AddDays(-1),
            RepairType = "Текущий",
            Description = "Первая неисправность",
            Result = "В процессе",
            PreviousEquipmentStatusId = 1
        });
        await context.SaveChangesAsync();

        var controller = new RepairRecordsController(context);

        var secondRepair = new RepairRecord
        {
            EquipmentId = 1,
            RepairDate = DateTime.Today,
            RepairType = "Аварийный",
            Description = "Вторая неисправность",
            Result = "В процессе"
        };

        var response = await controller.PostRepairRecord(secondRepair);

        Assert.IsType<ConflictObjectResult>(response.Result);
    }

    [Fact]
    public async Task PutRepairRecord_WhenRepairCompletes_RestoresPreviousStatus()
    {
        using var context = CreateContext();

        var equipment = await context.Equipments.SingleAsync(e => e.Id == 1);
        equipment.EquipmentStatusId = 2;

        var repairDate = DateTime.Today.AddDays(-3);

        context.RepairRecords.Add(new RepairRecord
        {
            Id = 1,
            EquipmentId = 1,
            RepairDate = repairDate,
            RepairType = "Текущий",
            Description = "Неисправность",
            Result = "В процессе",
            PreviousEquipmentStatusId = 1
        });

        context.LifecycleEvents.Add(new LifecycleEvent
        {
            Id = 1,
            EquipmentId = 1,
            EventDate = repairDate,
            EventType = "Ремонт",
            Description = "Ремонт начат",
            EquipmentStatusId = 2
        });

        await context.SaveChangesAsync();

        var controller = new RepairRecordsController(context);

        var update = new RepairRecord
        {
            Id = 1,
            EquipmentId = 1,
            RepairDate = repairDate,
            RepairType = "Текущий",
            Description = "Неисправность устранена",
            WorkPerformed = "Замена узла",
            Result = "Завершён успешно",
            CompletionDate = null,
            Technician = "Инженер"
        };

        var result = await controller.PutRepairRecord(1, update);

        Assert.IsType<NoContentResult>(result);

        var savedRepair = await context.RepairRecords.SingleAsync(r => r.Id == 1);
        Assert.Equal("Завершён успешно", savedRepair.Result);
        Assert.True(savedRepair.CompletionDate.HasValue);
        Assert.Equal(DateTime.Today, savedRepair.CompletionDate.Value);

        var savedEquipment = await context.Equipments.SingleAsync(e => e.Id == 1);
        Assert.Equal(1, savedEquipment.EquipmentStatusId);

        Assert.True(await context.LifecycleEvents.AnyAsync(e =>
            e.EquipmentId == 1 &&
            e.EventType == "Изменение статуса" &&
            e.EquipmentStatusId == 1));

        var repairEvent = await context.LifecycleEvents
            .SingleAsync(e => e.Id == 1);

        Assert.Equal(1, repairEvent.EquipmentStatusId);
        Assert.Contains("Завершён успешно", repairEvent.Description);
    }

    [Fact]
    public async Task PostRepairRecord_ForDecommissionedEquipment_ReturnsBadRequest()
    {
        using var context = CreateContext();
        var controller = new RepairRecordsController(context);

        var record = new RepairRecord
        {
            EquipmentId = 2,
            RepairDate = DateTime.Today,
            RepairType = "Текущий",
            Description = "Неисправность",
            Result = "В процессе"
        };

        var response = await controller.PostRepairRecord(record);

        Assert.IsType<BadRequestObjectResult>(response.Result);
        Assert.False(await context.RepairRecords.AnyAsync());
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
