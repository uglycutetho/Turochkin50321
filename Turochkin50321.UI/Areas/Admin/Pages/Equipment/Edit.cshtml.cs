using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Equipment;

public class EditModel : PageModel
{
    private readonly IEquipmentService _equipmentService;
    private readonly IProductService _productService;
    private readonly IEquipmentStatusService _equipmentStatusService;

    public EditModel(
        IEquipmentService equipmentService,
        IProductService productService,
        IEquipmentStatusService equipmentStatusService)
    {
        _equipmentService = equipmentService;
        _productService = productService;
        _equipmentStatusService = equipmentStatusService;
    }

    [BindProperty]
    public Domain.Entities.Equipment Equipment { get; set; } = new();

    public List<SelectListItem> EquipmentModels { get; set; } = new();

    public List<SelectListItem> EquipmentStatuses { get; set; } = new();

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

        try
        {
            await _equipmentService.UpdateEquipmentAsync(
                Equipment.Id,
                Equipment);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;

            await LoadSelectListsAsync();

            return Page();
        }

        return RedirectToPage("./Index");
    }

    private async Task LoadSelectListsAsync()
    {
        var modelResponse =
            await _productService.GetAllProductsAsync();

        if (modelResponse.Success &&
            modelResponse.Data != null)
        {
            EquipmentModels = modelResponse.Data
                .Select(model => new SelectListItem
                {
                    Value = model.Id.ToString(),
                    Text = model.Name,
                    Selected = model.Id == Equipment.EquipmentModelId
                })
                .ToList();
        }

        var statusResponse =
            await _equipmentStatusService.GetStatusListAsync();

        if (statusResponse.Success &&
            statusResponse.Data != null)
        {
            EquipmentStatuses = statusResponse.Data
                .Where(status =>
                    status.IsActive ||
                    status.Id == Equipment.EquipmentStatusId)
                .Select(status => new SelectListItem
                {
                    Value = status.Id.ToString(),
                    Text = status.Name,
                    Selected = status.Id == Equipment.EquipmentStatusId
                })
                .ToList();
        }
    }
}