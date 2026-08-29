using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;
using Turochkin50321.UI.Controllers;
using Turochkin50321.UI.Services;

namespace Turochkin50321.Tests;

public class ProductControllerTests
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public ProductControllerTests()
    {
        _categoryService = Substitute.For<ICategoryService>();
        _productService = Substitute.For<IProductService>();

        var categories = new List<Category>
        {
            new() { Id = 1, Name = "Стационарные", NormalizedName = "stationary" },
            new() { Id = 2, Name = "Мобильные", NormalizedName = "mobile" },
            new() { Id = 3, Name = "Аппараты КТ", NormalizedName = "ct" },
            new() { Id = 4, Name = "Маммографы", NormalizedName = "mm" },
            new() { Id = 5, Name = "Дентальные", NormalizedName = "dental" }
        };

        _categoryService.GetCategoryListAsync()
            .Returns(Task.FromResult(new ResponseData<List<Category>>
            {
                Success = true,
                Data = categories
            }));

        _productService.GetProductListAsync(Arg.Any<string?>(), Arg.Any<int>())
            .Returns(Task.FromResult(new ResponseData<ListModel<EquipmentModel>>
            {
                Success = true,
                Data = new ListModel<EquipmentModel>
                {
                    Items = new List<EquipmentModel>
                    {
                        new() { Id = 1, Name = "Model A", Description = "A", Power = 50, CategoryId = 1 },
                        new() { Id = 2, Name = "Model B", Description = "B", Power = 60, CategoryId = 2 }
                    },
                    CurrentPage = 1,
                    TotalPages = 1
                }
            }));
    }

    [Fact]
    public async Task Index_PutsCategoriesIntoViewData()
    {
        var controller = new ProductController(_productService, _categoryService);

        var result = await controller.Index(null);

        var view = Assert.IsType<ViewResult>(result);
        var categories = Assert.IsType<List<Category>>(view.ViewData["categories"]);

        Assert.Equal(5, categories.Count);
        Assert.Equal("Все", view.ViewData["currentCategory"]);
    }

    [Fact]
    public async Task Index_WithCategory_SetsCorrectCurrentCategory()
    {
        var controller = new ProductController(_productService, _categoryService);

        var result = await controller.Index("mobile");

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("Мобильные", view.ViewData["currentCategory"]);

        await _productService.Received(1)
            .GetProductListAsync("mobile", 1);
    }

    [Fact]
    public async Task Index_WhenCategoryServiceFails_ReturnsNotFound()
    {
        const string errorMessage = "Ошибка получения категорий";

        _categoryService.GetCategoryListAsync()
            .Returns(Task.FromResult(new ResponseData<List<Category>>
            {
                Success = false,
                ErrorMessage = errorMessage,
                Data = new List<Category>()
            }));

        var controller = new ProductController(_productService, _categoryService);

        var result = await controller.Index(null);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(errorMessage, notFound.Value);
    }
}
