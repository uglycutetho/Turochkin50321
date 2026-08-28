using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Equipment;

public class DetailsModel : PageModel
{
    private readonly IEquipmentService _equipmentService;
    private readonly ILifecycleEventService _lifecycleEventService;
    private readonly IMaintenanceRecordService _maintenanceRecordService;
    private readonly IRepairRecordService _repairRecordService;

    public DetailsModel(
        IEquipmentService equipmentService,
        ILifecycleEventService lifecycleEventService,
        IMaintenanceRecordService maintenanceRecordService,
        IRepairRecordService repairRecordService)
    {
        _equipmentService = equipmentService;
        _lifecycleEventService = lifecycleEventService;
        _maintenanceRecordService = maintenanceRecordService;
        _repairRecordService = repairRecordService;
    }

    public Domain.Entities.Equipment Equipment { get; set; } = new();

    public List<LifecycleEvent> LifecycleEvents { get; set; } = new();

    public List<MaintenanceRecord> MaintenanceHistory { get; set; } = new();

    public List<MaintenanceRecord> PlannedMaintenance { get; set; } = new();

    public List<RepairRecord> RepairHistory { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // Получаем оборудование
        var equipmentResponse =
            await _equipmentService.GetEquipmentByIdAsync(id.Value);

        if (!equipmentResponse.Success ||
            equipmentResponse.Data == null)
        {
            return NotFound(
                equipmentResponse.ErrorMessage ??
                "Оборудование не найдено.");
        }

        Equipment = equipmentResponse.Data;

        // Получаем историю жизненного цикла
        var eventsResponse =
            await _lifecycleEventService
                .GetEventsByEquipmentAsync(id.Value);

        if (eventsResponse.Success &&
            eventsResponse.Data != null)
        {
            LifecycleEvents = eventsResponse.Data
                .OrderByDescending(e => e.EventDate)
                .ThenByDescending(e => e.Id)
                .ToList();
        }

        // Получаем записи технического обслуживания
        var maintenanceResponse =
            await _maintenanceRecordService
                .GetMaintenanceByEquipmentAsync(id.Value);

        if (maintenanceResponse.Success &&
            maintenanceResponse.Data != null)
        {
            var records =
                maintenanceResponse.Data.ToList();

            // История проведённых ТО
            MaintenanceHistory = records
                .OrderByDescending(m => m.MaintenanceDate)
                .ToList();

            // Предстоящие ТО
            PlannedMaintenance = records
                .Where(m =>
                    m.NextMaintenanceDate.HasValue &&
                    m.NextMaintenanceDate.Value.Date >= DateTime.Today)
                .OrderBy(m => m.NextMaintenanceDate)
                .Take(1)
                .ToList();
        }

        // Получаем историю ремонтов
        var repairResponse =
            await _repairRecordService
                .GetRepairsByEquipmentAsync(id.Value);

        if (repairResponse.Success &&
            repairResponse.Data != null)
        {
            RepairHistory = repairResponse.Data
                .OrderByDescending(r => r.RepairDate)
                .ToList();
        }

        return Page();
    }
}