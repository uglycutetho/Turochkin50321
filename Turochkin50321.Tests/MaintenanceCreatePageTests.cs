using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NSubstitute;
using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;
using Turochkin50321.UI.Areas.Admin.Pages.Maintenance;
using Turochkin50321.UI.Services;

namespace Turochkin50321.Tests;

public class MaintenanceCreatePageTests
{
    private readonly IEquipmentService _equipmentService;
    private readonly IMaintenanceRecordService _maintenanceService;

    public MaintenanceCreatePageTests()
    {
        _equipmentService = Substitute.For<IEquipmentService>();
        _maintenanceService = Substitute.For<IMaintenanceRecordService>();
    }

    [Fact]
    public async Task OnGet_WithMaintenanceType_PreselectsTypeAndTodayDate()
    {
        ConfigureEquipment("В эксплуатации");

        var page = new CreateModel(_equipmentService, _maintenanceService);

        var result = await page.OnGetAsync(1, "Полугодовое");

        Assert.IsType<PageResult>(result);
        Assert.Equal(1, page.MaintenanceRecord.EquipmentId);
        Assert.Equal(DateTime.Today, page.MaintenanceRecord.MaintenanceDate);
        Assert.Equal("Полугодовое", page.MaintenanceRecord.MaintenanceType);
        Assert.Contains(page.MaintenanceTypes, x => x.Value == "Полугодовое");
    }

    [Fact]
    public async Task OnPost_ForSemiannualMaintenance_AutomaticallySetsNextDateAfterSixMonths()
    {
        ConfigureEquipment("В эксплуатации");
        ConfigureSuccessfulCreate();

        var maintenanceDate = new DateTime(2026, 8, 28);
        var page = new CreateModel(_equipmentService, _maintenanceService)
        {
            MaintenanceRecord = new MaintenanceRecord
            {
                EquipmentId = 1,
                MaintenanceDate = maintenanceDate,
                MaintenanceType = "Полугодовое",
                Description = "Проверка оборудования",
                Result = "Исправно",
                NextMaintenanceDate = null
            }
        };

        var result = await page.OnPostAsync();

        var redirect = Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal("/Equipment/Details", redirect.PageName);
        Assert.Equal(maintenanceDate.AddMonths(6), page.MaintenanceRecord.NextMaintenanceDate);

        await _maintenanceService.Received(1)
            .CreateMaintenanceAsync(page.MaintenanceRecord);
    }

    [Fact]
    public async Task OnPost_ForSemiannualMaintenance_DoesNotOverwriteManualNextDate()
    {
        ConfigureEquipment("В эксплуатации");
        ConfigureSuccessfulCreate();

        var manualNextDate = new DateTime(2027, 3, 15);
        var page = new CreateModel(_equipmentService, _maintenanceService)
        {
            MaintenanceRecord = new MaintenanceRecord
            {
                EquipmentId = 1,
                MaintenanceDate = new DateTime(2026, 8, 28),
                MaintenanceType = "Полугодовое",
                Description = "Проверка оборудования",
                Result = "Исправно",
                NextMaintenanceDate = manualNextDate
            }
        };

        var result = await page.OnPostAsync();

        Assert.IsType<RedirectToPageResult>(result);
        Assert.Equal(manualNextDate, page.MaintenanceRecord.NextMaintenanceDate);
    }

    [Fact]
    public async Task OnPost_ForDecommissionedEquipment_DoesNotCreateMaintenance()
    {
        ConfigureEquipment("Списано");

        var page = new CreateModel(_equipmentService, _maintenanceService)
        {
            MaintenanceRecord = new MaintenanceRecord
            {
                EquipmentId = 1,
                MaintenanceDate = DateTime.Today,
                MaintenanceType = "Плановое",
                Description = "Проверка",
                Result = "Исправно"
            }
        };

        var result = await page.OnPostAsync();

        Assert.IsType<PageResult>(result);
        Assert.NotNull(page.ErrorMessage);

        await _maintenanceService.DidNotReceive()
            .CreateMaintenanceAsync(Arg.Any<MaintenanceRecord>());
    }

    private void ConfigureEquipment(string statusName)
    {
        var equipment = new Equipment
        {
            Id = 1,
            SerialNumber = "SN-001",
            EquipmentStatusId = 1,
            EquipmentStatus = new EquipmentStatus
            {
                Id = 1,
                Name = statusName,
                IsActive = true
            }
        };

        _equipmentService.GetEquipmentByIdAsync(1)
            .Returns(Task.FromResult(new ResponseData<Equipment>
            {
                Success = true,
                Data = equipment
            }));
    }

    private void ConfigureSuccessfulCreate()
    {
        _maintenanceService.CreateMaintenanceAsync(Arg.Any<MaintenanceRecord>())
            .Returns(call => Task.FromResult(new ResponseData<MaintenanceRecord>
            {
                Success = true,
                Data = call.Arg<MaintenanceRecord>()
            }));
    }
}
