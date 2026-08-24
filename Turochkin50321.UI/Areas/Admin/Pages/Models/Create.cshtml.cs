using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Models;

public class CreateModel(
    ICategoryService categoryService,
    IProductService productService,
    IManufacturerService manufacturerService) : PageModel
{
    [BindProperty]
    public EquipmentModel XRay { get; set; } = default!;

    [BindProperty]
    public IFormFile? ImageFile { get; set; }

    public List<SelectListItem> Categories { get; set; } = new();

    public List<SelectListItem> Manufacturers { get; set; } = new();

    public async Task<IActionResult> OnGet()
    {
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

        await productService.CreateProductAsync(
            XRay,
            ImageFile);

        return RedirectToPage("./Index");
    }

    private async Task LoadSelectListsAsync()
    {
        var categoryListData =
            await categoryService.GetCategoryListAsync();

        Categories = categoryListData.Data!
            .Select(category => new SelectListItem
            {
                Value = category.Id.ToString(),
                Text = category.Name
            })
            .ToList();

        var manufacturerListData =
            await manufacturerService.GetManufacturerListAsync();

        Manufacturers = manufacturerListData.Data!
            .Select(manufacturer => new SelectListItem
            {
                Value = manufacturer.Id.ToString(),
                Text = manufacturer.Name
            })
            .ToList();
    }
}