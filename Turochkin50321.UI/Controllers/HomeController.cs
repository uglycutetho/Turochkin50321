using Microsoft.AspNetCore.Mvc;
using Turochkin50321.UI.Models;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Controllers;

public class HomeController : Controller
{
    private readonly IDashboardService _dashboardService;
    private readonly ICategoryService _categoryService;

    public HomeController(
        IDashboardService dashboardService,
        ICategoryService categoryService)
    {
        _dashboardService = dashboardService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel();

        // Категории нужны всем пользователям
        // для карусели видов оборудования
        var categoryResponse =
            await _categoryService.GetCategoryListAsync();

        if (categoryResponse.Success &&
            categoryResponse.Data != null)
        {
            model.Categories = categoryResponse.Data;
        }

        // Аналитику загружаем только для администратора
        if (User.Identity?.IsAuthenticated == true &&
            User.IsInRole("admin"))
        {
            model.Dashboard =
                await _dashboardService.GetDashboardAsync();
        }

        return View(model);
    }
}