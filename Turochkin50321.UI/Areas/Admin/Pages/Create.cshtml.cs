using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages;

public class CreateModel(
    ICategoryService categoryService,
    IProductService productService) : PageModel
{
    public async Task<IActionResult> OnGet()
    {
        var categoryListData = await categoryService.GetCategoryListAsync();

        ViewData["CategoryId"] =
            new SelectList(categoryListData.Data, "Id", "Name");

        return Page();
    }

    [BindProperty]
    public EquipmentModel XRay { get; set; } = default!;

    [BindProperty]
    public IFormFile? ImageFile { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        await productService.CreateProductAsync(XRay, ImageFile);

        return RedirectToPage("./Index");
    }
}