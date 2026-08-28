using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Models.Dashboard;

namespace Turochkin50321.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Dashboard
    [HttpGet]
    public async Task<ActionResult<DashboardSummary>> GetDashboard()
    {
        var today = DateTime.Today;

        var totalEquipment =
            await _context.Equipments.CountAsync();

        var operatingEquipment =
            await _context.Equipments
                .CountAsync(e =>
                    e.EquipmentStatus != null &&
                    e.EquipmentStatus.Name == "В эксплуатации");

        var repairEquipment =
            await _context.Equipments
                .CountAsync(e =>
                    e.EquipmentStatus != null &&
                    e.EquipmentStatus.Name == "В ремонте");

        var decommissionedEquipment =
            await _context.Equipments
                .CountAsync(e =>
                    e.EquipmentStatus != null &&
                    e.EquipmentStatus.Name == "Списано");

        // Ближайшие ТО
        var upcomingMaintenanceRecords =
            await _context.MaintenanceRecords
                .Where(m =>
                    m.NextMaintenanceDate.HasValue &&
                    m.NextMaintenanceDate.Value.Date >= today)
                .Include(m => m.Equipment)
                    .ThenInclude(e => e.EquipmentModel)
                .ToListAsync();

        var upcomingMaintenance =
            upcomingMaintenanceRecords

                // Группируем планы по конкретным аппаратам
                .GroupBy(m => m.EquipmentId)

                // Для каждого аппарата берём ближайшее
                // реально предстоящее ТО
                .Select(group => group
                    .OrderBy(m => m.NextMaintenanceDate)
                    .ThenBy(m => m.Id)
                    .First())

                // Теперь сравниваем разные аппараты между собой
                .OrderBy(m => m.NextMaintenanceDate)

                // На Dashboard показываем ближайшие 5
                .Take(5)

                .Select(m => new DashboardMaintenanceItem
                {
                    EquipmentId = m.EquipmentId,

                    InventoryNumber =
                        m.Equipment?.InventoryNumber ?? "-",

                    EquipmentName =
                        m.Equipment?.EquipmentModel?.Name
                        ?? "Неизвестная модель",

                    NextMaintenanceDate =
                        m.NextMaintenanceDate!.Value
                })
                .ToList();

        // Активные ремонты
        var activeRepairs =
            await _context.RepairRecords
                .Where(r =>
                    r.Result == "В процессе")
                .OrderBy(r => r.RepairDate)
                .Take(5)
                .Include(r => r.Equipment)
                    .ThenInclude(e => e.EquipmentModel)
                .Select(r => new DashboardRepairItem
                {
                    EquipmentId = r.EquipmentId,

                    InventoryNumber =
                        r.Equipment != null
                            ? r.Equipment.InventoryNumber ?? "-"
                            : "-",

                    EquipmentName =
                        r.Equipment != null &&
                        r.Equipment.EquipmentModel != null
                            ? r.Equipment.EquipmentModel.Name
                            : "Неизвестная модель",

                    RepairDate =
                        r.RepairDate,

                    RepairType =
                        r.RepairType,

                    Technician =
                        r.Technician
                })
                .ToListAsync();

        // График по статусам
        var equipmentByStatus =
            await _context.Equipments
                .Where(e => e.EquipmentStatus != null)
                .GroupBy(e => e.EquipmentStatus!.Name)
                .Select(group => new DashboardChartItem
                {
                    Name = group.Key,
                    Count = group.Count()
                })
                .OrderByDescending(item => item.Count)
                .ToListAsync();

        // График по производителям
        var equipmentByManufacturer =
            await _context.Equipments
                .Where(e =>
                    e.EquipmentModel != null &&
                    e.EquipmentModel.ManufacturerEntity != null)
                .GroupBy(e =>
                    e.EquipmentModel!.ManufacturerEntity!.Name)
                .Select(group => new DashboardChartItem
                {
                    Name = group.Key,
                    Count = group.Count()
                })
                .OrderByDescending(item => item.Count)
                .ToListAsync();

        var dashboard = new DashboardSummary
        {
            TotalEquipment =
                totalEquipment,

            OperatingEquipment =
                operatingEquipment,

            RepairEquipment =
                repairEquipment,

            DecommissionedEquipment =
                decommissionedEquipment,

            UpcomingMaintenance =
                upcomingMaintenance,

            ActiveRepairs =
                activeRepairs,

            EquipmentByStatus =
                equipmentByStatus,

            EquipmentByManufacturer =
                equipmentByManufacturer
        };

        return dashboard;
    }
}