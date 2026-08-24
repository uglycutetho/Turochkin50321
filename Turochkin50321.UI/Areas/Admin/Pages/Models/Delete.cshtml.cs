using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Models
{
    public class DeleteModel(IProductService productService) : PageModel
    {
        [BindProperty]
        public EquipmentModel XRay { get; set; } = default!;



        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var result = await productService.GetProductByIdAsync(id.Value);

            if (result == null)
                return Content("result = null");

            if (result.Data == null)
                return Content("result.Data = null");

            XRay = result.Data;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            try
            {
                if (id == null)
                    return NotFound();

                await productService.DeleteProductAsync(id.Value);

                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                return Content(ex.ToString()); // ВАЖНО: покажет реальную строку ошибки
            }
        }


    }
}