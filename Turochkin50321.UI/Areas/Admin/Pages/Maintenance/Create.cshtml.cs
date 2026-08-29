using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Maintenance;

public class CreateModel : PageModel
{
    private readonly IEquipmentService _equipmentService;
    private readonly IMaintenanceRecordService _maintenanceService;

    public CreateModel(
        IEquipmentService equipmentService,
        IMaintenanceRecordService maintenanceService)
    {
        _equipmentService = equipmentService;
        _maintenanceService = maintenanceService;
    }

    [BindProperty]
    public MaintenanceRecord MaintenanceRecord { get; set; } = new();

    public Domain.Entities.Equipment Equipment { get; set; } = new();

    public List<SelectListItem> MaintenanceTypes { get; set; } = new();

    public List<SelectListItem> MaintenanceResults { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int? equipmentId, string? maintenanceType)
    {
        if (equipmentId == null)
        {
            return NotFound();
        }

        var equipmentResponse =
            await _equipmentService.GetEquipmentByIdAsync(equipmentId.Value);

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
                "Нельзя зарегистрировать техническое обслуживание для списанного оборудования.");
        }

        MaintenanceRecord.EquipmentId = equipmentId.Value;
        MaintenanceRecord.MaintenanceDate = DateTime.Today;

        if (!string.IsNullOrWhiteSpace(maintenanceType))
        {
            MaintenanceRecord.MaintenanceType = maintenanceType;
        }

        LoadSelectLists();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var equipmentResponse =
            await _equipmentService.GetEquipmentByIdAsync(
                MaintenanceRecord.EquipmentId);

        if (!equipmentResponse.Success ||
            equipmentResponse.Data == null)
        {
            return NotFound("Оборудование не найдено.");
        }

        Equipment = equipmentResponse.Data;

        if (Equipment.EquipmentStatus?.Name == "Списано")
        {
            ErrorMessage =
                "Нельзя зарегистрировать техническое обслуживание для списанного оборудования.";

            LoadSelectLists();

            return Page();
        }

        if (!ModelState.IsValid)
        {
            LoadSelectLists();

            return Page();
        }

        // Для полугодового ТО автоматически назначаем
        // следующее обслуживание через 6 месяцев,
        // если пользователь сам не указал дату.
        if (MaintenanceRecord.MaintenanceType == "Полугодовое" &&
            !MaintenanceRecord.NextMaintenanceDate.HasValue)
        {
            MaintenanceRecord.NextMaintenanceDate =
                MaintenanceRecord.MaintenanceDate.AddMonths(6);
        }

        var response =
            await _maintenanceService.CreateMaintenanceAsync(
                MaintenanceRecord);

        if (!response.Success)
        {
            ErrorMessage =
                response.ErrorMessage ??
                "Не удалось сохранить техническое обслуживание.";

            LoadSelectLists();

            return Page();
        }

        return RedirectToPage(
            "/Equipment/Details",
            new { id = MaintenanceRecord.EquipmentId });
    }

    private void LoadSelectLists()
    {
        MaintenanceTypes = new List<SelectListItem>
        {
            new SelectListItem
            {
                Value = "Плановое",
                Text = "Плановое"
            },

            new SelectListItem
            {
                Value = "Полугодовое",
                Text = "Полугодовое"
            },

            new SelectListItem
            {
                Value = "Внеплановое",
                Text = "Внеплановое"
            }
        };

        MaintenanceResults = new List<SelectListItem>
        {
            new SelectListItem
            {
                Value = "Исправно",
                Text = "Исправно"
            },

            new SelectListItem
            {
                Value = "Выявлена неисправность",
                Text = "Выявлена неисправность"
            },

            new SelectListItem
            {
                Value = "Требуется ремонт",
                Text = "Требуется ремонт"
            }
        };
    }
}