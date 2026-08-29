using Microsoft.AspNetCore.Mvc.RazorPages;
using NSubstitute;
using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;
using Turochkin50321.UI.Areas.Admin.Pages.Equipment;
using Turochkin50321.UI.Services;

namespace Turochkin50321.Tests;

public class EquipmentDetailsPageTests
{
    [Fact]
    public async Task OnGet_BuildsAllFutureMaintenanceSortedByNextDate()
    {
        var equipmentService = Substitute.For<IEquipmentService>();
        var lifecycleService = Substitute.For<ILifecycleEventService>();
        var maintenanceService = Substitute.For<IMaintenanceRecordService>();
        var repairService = Substitute.For<IRepairRecordService>();

        var equipment = new Equipment
        {
            Id = 1,
            SerialNumber = "SN-001",
            EquipmentStatusId = 1,
            EquipmentStatus = new EquipmentStatus
            {
                Id = 1,
                Name = "В эксплуатации",
                IsActive = true
            }
        };

        equipmentService.GetEquipmentByIdAsync(1)
            .Returns(Task.FromResult(new ResponseData<Equipment>
            {
                Success = true,
                Data = equipment
            }));

        var records = new List<MaintenanceRecord>
        {
            new()
            {
                Id = 1,
                EquipmentId = 1,
                MaintenanceDate = DateTime.Today.AddMonths(-8),
                MaintenanceType = "Плановое",
                Description = "A",
                Result = "Исправно",
                NextMaintenanceDate = DateTime.Today.AddDays(20)
            },
            new()
            {
                Id = 2,
                EquipmentId = 1,
                MaintenanceDate = DateTime.Today.AddMonths(-7),
                MaintenanceType = "Полугодовое",
                Description = "B",
                Result = "Исправно",
                NextMaintenanceDate = DateTime.Today.AddDays(5)
            },
            new()
            {
                Id = 3,
                EquipmentId = 1,
                MaintenanceDate = DateTime.Today.AddMonths(-10),
                MaintenanceType = "Плановое",
                Description = "C",
                Result = "Исправно",
                NextMaintenanceDate = DateTime.Today.AddDays(-1)
            }
        };

        maintenanceService.GetMaintenanceByEquipmentAsync(1)
            .Returns(Task.FromResult(new ResponseData<IEnumerable<MaintenanceRecord>>
            {
                Success = true,
                Data = records
            }));

        lifecycleService.GetEventsByEquipmentAsync(1)
            .Returns(Task.FromResult(new ResponseData<IEnumerable<LifecycleEvent>>
            {
                Success = true,
                Data = Array.Empty<LifecycleEvent>()
            }));

        repairService.GetRepairsByEquipmentAsync(1)
            .Returns(Task.FromResult(new ResponseData<IEnumerable<RepairRecord>>
            {
                Success = true,
                Data = Array.Empty<RepairRecord>()
            }));

        var page = new DetailsModel(
            equipmentService,
            lifecycleService,
            maintenanceService,
            repairService);

        var result = await page.OnGetAsync(1);

        Assert.IsType<PageResult>(result);
        Assert.Equal(3, page.MaintenanceHistory.Count);
        Assert.Equal(2, page.PlannedMaintenance.Count);
        Assert.Equal(2, page.PlannedMaintenance[0].Id);
        Assert.Equal(1, page.PlannedMaintenance[1].Id);
        Assert.DoesNotContain(page.PlannedMaintenance, m => m.Id == 3);
    }
}
