using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Equipment;

public class DeleteModel : PageModel
{
    private readonly IEquipmentService _equipmentService;

    public DeleteModel(IEquipmentService equipmentService)
    {
        _equipmentService = equipmentService;
    }

    [BindProperty]
    public Domain.Entities.Equipment Equipment { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
            return NotFound();

        var response =
            await _equipmentService.GetEquipmentByIdAsync(id.Value);

        if (!response.Success || response.Data == null)
        {
            return NotFound(
                response.ErrorMessage ?? "Оборудование не найдено.");
        }

        Equipment = response.Data;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        try
        {
            await _equipmentService.DeleteEquipmentAsync(Equipment.Id);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;

            var response =
                await _equipmentService.GetEquipmentByIdAsync(Equipment.Id);

            if (response.Success && response.Data != null)
            {
                Equipment = response.Data;
            }

            return Page();
        }

        return RedirectToPage("./Index");
    }

    public async Task<IActionResult> OnPostDecommissionAsync()
    {
        try
        {
            await _equipmentService.DecommissionEquipmentAsync(
                Equipment.Id);

            return RedirectToPage(
                "./Details",
                new { id = Equipment.Id });
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;

            var response =
                await _equipmentService.GetEquipmentByIdAsync(
                    Equipment.Id);

            if (response.Success && response.Data != null)
            {
                Equipment = response.Data;
            }

            return Page();
        }
    }
}