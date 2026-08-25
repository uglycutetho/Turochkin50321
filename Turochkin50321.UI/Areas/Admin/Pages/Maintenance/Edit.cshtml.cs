using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Maintenance;

public class EditModel : PageModel
{
    private readonly IEquipmentService _equipmentService;
    private readonly IMaintenanceRecordService _maintenanceService;

    public EditModel(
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

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var maintenanceResponse =
            await _maintenanceService.GetMaintenanceByIdAsync(id.Value);

        if (!maintenanceResponse.Success ||
            maintenanceResponse.Data == null)
        {
            return NotFound(
                maintenanceResponse.ErrorMessage ??
                "Запись технического обслуживания не найдена.");
        }

        MaintenanceRecord = maintenanceResponse.Data;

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
            return BadRequest(
                "Нельзя изменять техническое обслуживание для списанного оборудования.");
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
                "Нельзя изменять техническое обслуживание для списанного оборудования.";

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
        // если дата не указана.
        if (MaintenanceRecord.MaintenanceType == "Полугодовое" &&
            !MaintenanceRecord.NextMaintenanceDate.HasValue)
        {
            MaintenanceRecord.NextMaintenanceDate =
                MaintenanceRecord.MaintenanceDate.AddMonths(6);
        }

        try
        {
            await _maintenanceService.UpdateMaintenanceAsync(
                MaintenanceRecord.Id,
                MaintenanceRecord);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;

            LoadSelectLists();

            return Page();
        }

        return RedirectToPage(
            "/Equipment/Details",
            new { id = MaintenanceRecord.EquipmentId });
    }

    public async Task<IActionResult> OnPostDeleteAsync()
    {
        var maintenanceResponse =
            await _maintenanceService.GetMaintenanceByIdAsync(
                MaintenanceRecord.Id);

        if (!maintenanceResponse.Success ||
            maintenanceResponse.Data == null)
        {
            return NotFound(
                maintenanceResponse.ErrorMessage ??
                "Запись технического обслуживания не найдена.");
        }

        var equipmentId =
            maintenanceResponse.Data.EquipmentId;

        try
        {
            await _maintenanceService.DeleteMaintenanceAsync(
                MaintenanceRecord.Id);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;

            MaintenanceRecord = maintenanceResponse.Data;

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