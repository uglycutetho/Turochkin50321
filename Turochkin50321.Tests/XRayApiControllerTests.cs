using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Turochkin50321.API.Controllers;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Models;
using Xunit;

namespace Turochkin50321.Tests;

public class XRaysControllerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _contextOptions;
    private readonly IWebHostEnvironment _env;

    public XRaysControllerTests()
    {
        _env = Substitute.For<IWebHostEnvironment>();

        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        _contextOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = CreateContext();
        context.Database.EnsureCreated();

        SeedData(context);
    }


    private AppDbContext CreateContext()
        => new AppDbContext(_contextOptions);

    private void SeedData(AppDbContext context)
    {
        var cat1 = new Category { Id = 1, Name = "Cat1", NormalizedName = "cat1" };
        var cat2 = new Category { Id = 2, Name = "Cat2", NormalizedName = "cat2" };

        context.Categories.AddRange(cat1, cat2);

        var xrays = new List<XRay>
        {
            new XRay
            {
                Id = 1,
                Name = "A",
                Description = "desc",
                Manufacturer = "m1",
                Power = 100,
                Image = "img",
                Category = cat1
            },
            new XRay
            {
                Id = 2,
                Name = "B",
                Description = "desc",
                Manufacturer = "m1",
                Power = 100,
                Image = "img",
                Category = cat1
            },
            new XRay
            {
                Id = 3,
                Name = "C",
                Description = "desc",
                Manufacturer = "m1",
                Power = 100,
                Image = "img",
                Category = cat2
            },
            new XRay
            {
                Id = 4,
                Name = "D",
                Description = "desc",
                Manufacturer = "m1",
                Power = 100,
                Image = "img",
                Category = cat2
            },
            new XRay
            {
                Id = 5,
                Name = "E",
                Description = "desc",
                Manufacturer = "m1",
                Power = 100,
                Image = "img",
                Category = cat2
            }
        };

        context.XRays.AddRange(xrays);
        context.SaveChanges();
    }


    [Fact]
    public async Task ControllerFiltersCategory()
    {
        using var context = CreateContext();
        var controller = new XRaysController(context, _env);

        var response = await controller.GetXRay("cat1");

        var result = Assert.IsType<ActionResult<ResponseData<ListModel<XRay>>>>(response);
        var value = Assert.IsType<ResponseData<ListModel<XRay>>>(result.Value);

        var items = value.Data.Items;

        Assert.All(items, x => Assert.Equal("cat1", x.Category.NormalizedName));
    }


    [Theory]
    [InlineData(2, 3)] // pageSize=2 => 5 items => 3 pages
    [InlineData(3, 2)] // pageSize=3 => 5 items => 2 pages
    public async Task ControllerReturnsCorrectPagesCount(int size, int expectedPages)
    {
        using var context = CreateContext();
        var controller = new XRaysController(context, _env);

        var response = await controller.GetXRay(null, 1, size);

        var value = response.Value;

        Assert.Equal(expectedPages, value.Data.TotalPages);
    }


    [Fact]
    public async Task ControllerReturnsCorrectPage()
    {
        using var context = CreateContext();
        var controller = new XRaysController(context, _env);

        int pageSize = 2;
        int pageNo = 2;

        var all = context.XRays.ToList();
        var expectedFirstItem = all[2]; // 0-based: page2 starts at index 2

        var response = await controller.GetXRay(null, pageNo, pageSize);

        var value = response.Value;

        var items = value.Data.Items;

        Assert.Equal(pageNo, value.Data.CurrentPage);
        Assert.Equal(pageSize, items.Count);
        Assert.Equal(expectedFirstItem.Id, items[0].Id);
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}