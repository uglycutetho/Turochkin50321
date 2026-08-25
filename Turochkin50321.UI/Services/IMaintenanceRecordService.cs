using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Services;

public interface IMaintenanceRecordService
{
    Task<ResponseData<IEnumerable<MaintenanceRecord>>> GetMaintenanceListAsync();

    Task<ResponseData<IEnumerable<MaintenanceRecord>>>
        GetMaintenanceByEquipmentAsync(int equipmentId);

    Task<ResponseData<MaintenanceRecord>>
        GetMaintenanceByIdAsync(int id);

    Task<ResponseData<MaintenanceRecord>>
        CreateMaintenanceAsync(MaintenanceRecord record);

    Task UpdateMaintenanceAsync(
        int id,
        MaintenanceRecord record);

    Task DeleteMaintenanceAsync(int id);
}