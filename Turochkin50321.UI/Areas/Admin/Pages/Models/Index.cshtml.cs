using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Models;

[Authorize(Policy = "admin")]
public class IndexModel : PageModel
{
    private readonly IProductService _productService;

    public IndexModel(IProductService productService)
    {
        _productService = productService;
    }

    public List<EquipmentModel> XRays { get; set; } = new();

    public int CurrentPage { get; set; } = 1;

    public int TotalPages { get; set; } = 1;

    public async Task OnGetAsync(int? pageNo = 1)
    {
        var response =
            await _productService.GetProductListAsync(
                null,
                pageNo ?? 1);

        if (response.Success &&
            response.Data != null)
        {
            XRays = response.Data.Items;
            CurrentPage = response.Data.CurrentPage;
            TotalPages = response.Data.TotalPages;
        }
    }
}