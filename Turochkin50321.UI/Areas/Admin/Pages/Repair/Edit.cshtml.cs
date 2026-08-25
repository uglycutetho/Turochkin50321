using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Repair;

public class EditModel : PageModel
{
    private readonly IEquipmentService _equipmentService;
    private readonly IRepairRecordService _repairService;

    public EditModel(
        IEquipmentService equipmentService,
        IRepairRecordService repairService)
    {
        _equipmentService = equipmentService;
        _repairService = repairService;
    }

    [BindProperty]
    public RepairRecord RepairRecord { get; set; } = new();

    public Domain.Entities.Equipment Equipment { get; set; } = new();

    public List<SelectListItem> RepairTypes { get; set; } = new();

    public List<SelectListItem> RepairResults { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var repairResponse =
            await _repairService.GetRepairByIdAsync(id.Value);

        if (!repairResponse.Success ||
            repairResponse.Data == null)
        {
            return NotFound(
                repairResponse.ErrorMessage ??
                "Запись ремонта не найдена.");
        }

        RepairRecord = repairResponse.Data;

        var equipmentResponse =
            await _equipmentService.GetEquipmentByIdAsync(
                RepairRecord.EquipmentId);

        if (!equipmentResponse.Success ||
            equipmentResponse.Data == null)
        {
            return NotFound(
                "Оборудование не найдено.");
        }

        Equipment = equipmentResponse.Data;

        if (Equipment.EquipmentStatus?.Name == "Списано")
        {
            return BadRequest(
                "Нельзя изменять ремонт списанного оборудования.");
        }

        LoadSelectLists();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var equipmentResponse =
            await _equipmentService.GetEquipmentByIdAsync(
                RepairRecord.EquipmentId);

        if (!equipmentResponse.Success ||
            equipmentResponse.Data == null)
        {
            return NotFound(
                "Оборудование не найдено.");
        }

        Equipment = equipmentResponse.Data;

        if (Equipment.EquipmentStatus?.Name == "Списано")
        {
            ErrorMessage =
                "Нельзя изменять ремонт списанного оборудования.";

            LoadSelectLists();

            return Page();
        }

        if (!ModelState.IsValid)
        {
            LoadSelectLists();

            return Page();
        }

        if (RepairRecord.Result == "Завершён успешно" &&
            !RepairRecord.CompletionDate.HasValue)
        {
            RepairRecord.CompletionDate = DateTime.Today;
        }

        try
        {
            await _repairService.UpdateRepairAsync(
                RepairRecord.Id,
                RepairRecord);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;

            LoadSelectLists();

            return Page();
        }

        return RedirectToPage(
            "/Equipment/Details",
            new { id = RepairRecord.EquipmentId });
    }

    public async Task<IActionResult> OnPostDeleteAsync()
    {
        var repairResponse =
            await _repairService.GetRepairByIdAsync(
                RepairRecord.Id);

        if (!repairResponse.Success ||
            repairResponse.Data == null)
        {
            return NotFound(
                repairResponse.ErrorMessage ??
                "Запись ремонта не найдена.");
        }

        var equipmentId =
            repairResponse.Data.EquipmentId;

        try
        {
            await _repairService.DeleteRepairAsync(
                RepairRecord.Id);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;

            RepairRecord = repairResponse.Data;

            var equipmentResponse =
                await _equipmentService.GetEquipmentByIdAsync(
                    equipmentId);

            if (equipmentResponse.Success &&
                equipmentResponse.Data != null)
            {
                Equipment = equipmentResponse.Data;
            }

            LoadSelectLists();

            return Page();
        }

        return RedirectToPage(
            "/Equipment/Details",
            new { id = equipmentId });
    }

    private void LoadSelectLists()
    {
        RepairTypes = new List<SelectListItem>
        {
            new SelectListItem
            {
                Value = "Текущий",
                Text = "Текущий"
            },
            new SelectListItem
            {
                Value = "Аварийный",
                Text = "Аварийный"
            },
            new SelectListItem
            {
                Value = "Капитальный",
                Text = "Капитальный"
            }
        };

        RepairResults = new List<SelectListItem>
        {
            new SelectListItem
            {
                Value = "В процессе",
                Text = "В процессе"
            },
            new SelectListItem
            {
                Value = "Завершён успешно",
                Text = "Завершён успешно"
            },
            new SelectListItem
            {
                Value = "Требуется дополнительный ремонт",
                Text = "Требуется дополнительный ремонт"
            }
        };
    }
}