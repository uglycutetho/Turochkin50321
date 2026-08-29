using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Controllers;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.Tests;

public class EquipmentRequestsControllerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _options;

    public EquipmentRequestsControllerTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = CreateContext();
        context.Database.EnsureCreated();
        SeedModels(context);
    }

    private AppDbContext CreateContext() => new(_options);

    private static void SeedModels(AppDbContext context)
    {
        context.Categories.Add(new Category
        {
            Id = 1,
            Name = "Стационарные",
            NormalizedName = "stationary"
        });

        context.XRays.AddRange(
            new EquipmentModel
            {
                Id = 1,
                Name = "Model A",
                Description = "Description A",
                Power = 50,
                CategoryId = 1
            },
            new EquipmentModel
            {
                Id = 2,
                Name = "Model B",
                Description = "Description B",
                Power = 60,
                CategoryId = 1
            });

        context.SaveChanges();
    }

    [Fact]
    public async Task PostEquipmentRequest_WithValidItems_FillsModelNamesAndCreatesNewRequest()
    {
        using var context = CreateContext();
        var controller = new EquipmentRequestsController(context);

        var request = new EquipmentRequest
        {
            Organization = "Больница №1",
            ContactPerson = "Иван Иванов",
            Phone = "+375291112233",
            Email = "hospital@example.com",
            Status = "Закрыта",
            Items = new List<EquipmentRequestItem>
            {
                new() { EquipmentModelId = 1, Quantity = 2 },
                new() { EquipmentModelId = 2, Quantity = 1 }
            }
        };

        var response = await controller.PostEquipmentRequest(request);

        var created = Assert.IsType<CreatedAtActionResult>(response.Result);
        var saved = Assert.IsType<EquipmentRequest>(created.Value);

        Assert.True(saved.Id > 0);
        Assert.Equal("Новая", saved.Status);
        Assert.Equal("Model A", saved.Items[0].EquipmentModelName);
        Assert.Equal("Model B", saved.Items[1].EquipmentModelName);
        Assert.True(saved.CreatedDate <= DateTime.Now);
        Assert.True(saved.CreatedDate > DateTime.Now.AddMinutes(-1));
    }

    [Fact]
    public async Task PostEquipmentRequest_WithInvalidQuantity_ReturnsBadRequest()
    {
        using var context = CreateContext();
        var controller = new EquipmentRequestsController(context);

        var request = CreateValidRequest();
        request.Items[0].Quantity = 0;

        var response = await controller.PostEquipmentRequest(request);

        Assert.IsType<BadRequestObjectResult>(response.Result);
        Assert.False(await context.EquipmentRequests.AnyAsync());
    }

    [Fact]
    public async Task PostEquipmentRequest_WithUnknownModel_ReturnsBadRequest()
    {
        using var context = CreateContext();
        var controller = new EquipmentRequestsController(context);

        var request = CreateValidRequest();
        request.Items[0].EquipmentModelId = 999;

        var response = await controller.PostEquipmentRequest(request);

        Assert.IsType<BadRequestObjectResult>(response.Result);
    }

    [Fact]
    public async Task UpdateStatus_WithClosedStatus_UpdatesRequest()
    {
        using var context = CreateContext();

        var request = CreateValidRequest();
        request.Items.Clear();
        context.EquipmentRequests.Add(request);
        await context.SaveChangesAsync();

        var controller = new EquipmentRequestsController(context);

        var result = await controller.UpdateStatus(request.Id, "Закрыта");

        Assert.IsType<NoContentResult>(result);
        Assert.Equal("Закрыта", request.Status);
    }

    [Fact]
    public async Task UpdateStatus_WithUnknownStatus_ReturnsBadRequest()
    {
        using var context = CreateContext();

        var request = CreateValidRequest();
        request.Items.Clear();
        context.EquipmentRequests.Add(request);
        await context.SaveChangesAsync();

        var controller = new EquipmentRequestsController(context);

        var result = await controller.UpdateStatus(request.Id, "Несуществующий статус");

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Новая", request.Status);
    }

    private static EquipmentRequest CreateValidRequest()
    {
        return new EquipmentRequest
        {
            Organization = "Больница №1",
            ContactPerson = "Иван Иванов",
            Phone = "+375291112233",
            Email = "hospital@example.com",
            Status = "Новая",
            Items = new List<EquipmentRequestItem>
            {
                new() { EquipmentModelId = 1, Quantity = 1 }
            }
        };
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
