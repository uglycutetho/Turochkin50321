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

        public string? ErrorMessage { get; set; }


        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var result =
                await productService.GetProductByIdAsync(id.Value);

            if (result == null ||
                !result.Success ||
                result.Data == null)
            {
                return NotFound();
            }

            XRay = result.Data;

            return Page();
        }


        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            var result =
                await productService.GetProductByIdAsync(id.Value);

            if (result == null ||
                !result.Success ||
                result.Data == null)
            {
                return NotFound();
            }

            XRay = result.Data;


            try
            {
                await productService.DeleteProductAsync(id.Value);

                return RedirectToPage("./Index");
            }
            catch (HttpRequestException)
            {
                ErrorMessage =
                    "Невозможно удалить модель оборудования. " +
                    "Возможно, существуют зарегистрированные аппараты " +
                    "данной модели.";

                return Page();
            }
            catch (Exception)
            {
                ErrorMessage =
                    "Не удалось удалить модель оборудования. " +
                    "Она может использоваться другими объектами системы.";

                return Page();
            }
        }
    }
}