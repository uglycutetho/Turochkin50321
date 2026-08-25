using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Repair;

public class CreateModel : PageModel
{
    private readonly IEquipmentService _equipmentService;
    private readonly IRepairRecordService _repairService;

    public CreateModel(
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

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int? equipmentId)
    {
        if (equipmentId == null)
        {
            return NotFound();
        }

        var equipmentResponse =
            await _equipmentService
                .GetEquipmentByIdAsync(equipmentId.Value);

        if (!equipmentResponse.Success ||
            equipmentResponse.Data == null)
        {
            return NotFound(
                equipmentResponse.ErrorMessage ??
                "Оборудование не найдено.");
        }

        Equipment = equipmentResponse.Data;

        if (Equipment.EquipmentStatus?.Name == "Списано")
        {
            return BadRequest(
                "Нельзя зарегистрировать ремонт для списанного оборудования.");
        }

        if (Equipment.EquipmentStatus?.Name == "В ремонте")
        {
            return BadRequest(
                "Оборудование уже находится в ремонте.");
        }

        RepairRecord.EquipmentId = equipmentId.Value;
        RepairRecord.RepairDate = DateTime.Today;
        RepairRecord.Result = "В процессе";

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

        // При создании ремонт всегда начинается,
        // а не сразу завершается.
        RepairRecord.Result = "В процессе";
        RepairRecord.CompletionDate = null;

        if (!ModelState.IsValid)
        {
            LoadSelectLists();
            return Page();
        }

        var response =
            await _repairService.CreateRepairAsync(
                RepairRecord);

        if (!response.Success)
        {
            ErrorMessage =
                response.ErrorMessage ??
                "Не удалось зарегистрировать ремонт.";

            LoadSelectLists();

            return Page();
        }

        return RedirectToPage(
            "/Equipment/Details",
            new { id = RepairRecord.EquipmentId });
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
    }
}