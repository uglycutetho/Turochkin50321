using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.Tests;

public class XRaysControllerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _options;
    private readonly IWebHostEnvironment _environment;

    public XRaysControllerTests()
    {
        _environment = Substitute.For<IWebHostEnvironment>();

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
        var stationary = new Category
        {
            Id = 1,
            Name = "Стационарные",
            NormalizedName = "stationary"
        };

        var mobile = new Category
        {
            Id = 2,
            Name = "Мобильные",
            NormalizedName = "mobile"
        };

        var manufacturer = new Manufacturer
        {
            Id = 1,
            Name = "Test Manufacturer",
            Country = "Test Country"
        };

        context.Categories.AddRange(stationary, mobile);
        context.Manufacturers.Add(manufacturer);

        context.XRays.AddRange(
            new EquipmentModel
            {
                Id = 1,
                Name = "Stationary A",
                Description = "Description A",
                Power = 50,
                CategoryId = 1,
                ManufacturerId = 1
            },
            new EquipmentModel
            {
                Id = 2,
                Name = "Stationary B",
                Description = "Description B",
                Power = 60,
                CategoryId = 1,
                ManufacturerId = 1
            },
            new EquipmentModel
            {
                Id = 3,
                Name = "Mobile A",
                Description = "Description C",
                Power = 40,
                CategoryId = 2,
                ManufacturerId = 1
            },
            new EquipmentModel
            {
                Id = 4,
                Name = "Mobile B",
                Description = "Description D",
                Power = 45,
                CategoryId = 2,
                ManufacturerId = 1
            },
            new EquipmentModel
            {
                Id = 5,
                Name = "Mobile C",
                Description = "Description E",
                Power = 48,
                CategoryId = 2,
                ManufacturerId = 1
            });

        context.SaveChanges();
    }

    [Fact]
    public async Task GetXRay_WithCategory_FiltersModels()
    {
        using var context = CreateContext();
        var controller = new XRaysController(context, _environment);

        var response = await controller.GetXRay("stationary");

        Assert.NotNull(response.Value);
        var value = response.Value!;

        Assert.True(value.Success);
        Assert.Equal(2, value.Data.Items.Count);
        Assert.All(
            value.Data.Items,
            model => Assert.Equal("stationary", model.Category?.NormalizedName));
    }

    [Theory]
    [InlineData(2, 3)]
    [InlineData(3, 2)]
    public async Task GetXRay_ReturnsCorrectTotalPages(
        int pageSize,
        int expectedPages)
    {
        using var context = CreateContext();
        var controller = new XRaysController(context, _environment);

        var response = await controller.GetXRay(null, 1, pageSize);

        Assert.NotNull(response.Value);
        Assert.Equal(expectedPages, response.Value!.Data.TotalPages);
    }

    [Fact]
    public async Task GetXRay_ReturnsRequestedPageMetadataAndSize()
    {
        using var context = CreateContext();
        var controller = new XRaysController(context, _environment);

        var response = await controller.GetXRay(null, pageNo: 2, pageSize: 2);

        Assert.NotNull(response.Value);
        var page = response.Value!.Data;

        Assert.Equal(2, page.CurrentPage);
        Assert.Equal(3, page.TotalPages);
        Assert.Equal(2, page.Items.Count);
    }

    [Fact]
    public async Task DeleteXRay_WhenModelIsUsedByEquipment_ReturnsConflict()
    {
        using var context = CreateContext();

        context.EquipmentStatuses.Add(new EquipmentStatus
        {
            Id = 1,
            Name = "В эксплуатации",
            IsActive = true
        });

        context.Equipments.Add(new Equipment
        {
            Id = 1,
            EquipmentModelId = 1,
            EquipmentStatusId = 1,
            SerialNumber = "SN-001",
            InventoryNumber = "INV-TEST-0001"
        });

        await context.SaveChangesAsync();

        var controller = new XRaysController(context, _environment);

        var result = await controller.DeleteXRay(1);

        Assert.IsType<ConflictObjectResult>(result);
        Assert.True(await context.XRays.AnyAsync(m => m.Id == 1));
    }

    [Fact]
    public async Task GetXRay_WhenIdDoesNotExist_ReturnsFailedResponse()
    {
        using var context = CreateContext();
        var controller = new XRaysController(context, _environment);

        var response = await controller.GetXRay(999);

        Assert.NotNull(response.Value);
        Assert.False(response.Value!.Success);
        Assert.Null(response.Value.Data);
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
