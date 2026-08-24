using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Models
{
    public class EditModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IManufacturerService _manufacturerService;

        public EditModel(
            IProductService productService,
            ICategoryService categoryService,
            IManufacturerService manufacturerService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _manufacturerService = manufacturerService;
        }

        [BindProperty]
        public EquipmentModel XRay { get; set; } = default!;
        public List<Manufacturer> Manufacturers { get; set; } = new();
        public SelectList Categories { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var response = await _productService.GetProductByIdAsync(id.Value);

            if (!response.Success || response.Data == null)
                return NotFound(response.ErrorMessage);

            XRay = response.Data;

            await LoadSelectListsAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync();
                return Page();
            }

            await _productService.UpdateProductAsync(
                XRay.Id,
                XRay,
                null);

            return RedirectToPage("./Index");
        }

        private async Task LoadSelectListsAsync()
        {
            var categories =
                await _categoryService.GetCategoryListAsync();

            Categories = new SelectList(
                categories.Data,
                "Id",
                "Name",
                XRay.CategoryId);

            var manufacturers =
                await _manufacturerService.GetManufacturerListAsync();

            Manufacturers = manufacturers.Data?.ToList()
                ?? new List<Manufacturer>();
        }
    }
}