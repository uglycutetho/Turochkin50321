using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Controllers
{
    public class ProductController(IProductService pService,
        ICategoryService cService) : Controller
    {
        [Route("Catalog")]
        [Route("Catalog/{category}")]

        public async Task<IActionResult> Index(string? category, int pageNo=1)
        {
            // 1. категории
            var categoriesResponse = await cService.GetCategoryListAsync();

            if (!categoriesResponse.Success)
                return NotFound(categoriesResponse.ErrorMessage);

            var categories = categoriesResponse.Data;

            ViewData["categories"] = categories;

            // 2. текущая категория
            var currentCategory = string.IsNullOrEmpty(category)
                ? "Все"
                : categories.FirstOrDefault(c => c.NormalizedName == category)?.Name;

            ViewData["currentCategory"] = currentCategory;

            // 3. товары (фильтр)
            var productResponse = await pService.GetProductListAsync(category, pageNo);

            if (!productResponse.Success)
            {
                ViewData["Error"] = productResponse.ErrorMessage;
            }

            return View(productResponse.Data);
        }
    }
}
