using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages
{
    public class EditModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public EditModel(IProductService productService,
                         ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [BindProperty]
        public EquipmentModel XRay { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var response = await _productService.GetProductByIdAsync(id.Value);

            if (!response.Success || response.Data == null)
                return NotFound(response.ErrorMessage);

            XRay = response.Data;

            var categories = await _categoryService.GetCategoryListAsync();

            ViewData["CategoryId"] =
                new SelectList(categories.Data, "Id", "Name");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            await _productService.UpdateProductAsync(XRay.Id, XRay, null);

            return RedirectToPage("./Index");
        }
    }
}