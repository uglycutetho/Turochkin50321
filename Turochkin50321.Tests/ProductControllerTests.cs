using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;
using Turochkin50321.UI.Controllers;
using Turochkin50321.UI.Services;
using Xunit;

namespace Turochkin50321.Tests;

public class ProductControllerTests
{
    private IProductService _productService;
    private ICategoryService _categoryService;

    public ProductControllerTests()
    {
        SetupData();
    }


    [Fact]
    public async Task IndexPutsCategoriesToViewData()
    {
        // arrange
        var controller = new ProductController(_productService, _categoryService);

        // act
        var result = await controller.Index(null);

        // assert
        var view = Assert.IsType<ViewResult>(result);

        var categories = Assert.IsType<List<Category>>(
            view.ViewData["categories"]);

        Assert.Equal(6, categories.Count);
        Assert.Equal("Все", view.ViewData["currentCategory"]);
    }


    [Fact]
    public async Task IndexSetsCorrectCurrentCategory()
    {
        // arrange
        var categoriesResponse = await _categoryService.GetCategoryListAsync();
        var currentCategory = categoriesResponse.Data[0];

        var controller = new ProductController(_productService, _categoryService);

        // act
        var result = await controller.Index(currentCategory.NormalizedName);

        // assert
        var view = Assert.IsType<ViewResult>(result);

        Assert.Equal(currentCategory.Name, view.ViewData["currentCategory"]);
    }


    [Fact]
    public async Task IndexReturnsNotFound()
    {
        // arrange
        var errorMessage = "Test error";

        var badResponse = new ResponseData<List<Category>>
        {
            Success = false,
            ErrorMessage = errorMessage
        };

        _categoryService.GetCategoryListAsync()
            .Returns(Task.FromResult(badResponse));

        var controller = new ProductController(_productService, _categoryService);

        // act
        var result = await controller.Index(null);

        // assert
        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal(errorMessage, notFound.Value);
    }

    private void SetupData()
    {
        _categoryService = Substitute.For<ICategoryService>();
        _productService = Substitute.For<IProductService>();

        var categoriesResponse = new ResponseData<List<Category>>
        {
            Data = new List<Category>
            {
                new() { Id = 1, Name = "Стартеры", NormalizedName = "starters" },
                new() { Id = 2, Name = "Салаты", NormalizedName = "salads" },
                new() { Id = 3, Name = "Супы", NormalizedName = "soups" },
                new() { Id = 4, Name = "Основные блюда", NormalizedName = "main-dishes" },
                new() { Id = 5, Name = "Напитки", NormalizedName = "drinks" },
                new() { Id = 6, Name = "Десерты", NormalizedName = "desserts" }
            }
        };

        _categoryService.GetCategoryListAsync()
            .Returns(Task.FromResult(categoriesResponse));

        var productsResponse = new ResponseData<ListModel<XRay>>
        {
            Data = new ListModel<XRay>
            {
                Items = new List<XRay>
                {
                    new() { Id = 1 },
                    new() { Id = 2 },
                    new() { Id = 3 }
                }
            }
        };

        _productService.GetProductListAsync(Arg.Any<string?>(), Arg.Any<int>())
            .Returns(Task.FromResult(productsResponse));
    }
}