using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Services;

public interface IRepairRecordService
{
    Task<ResponseData<IEnumerable<RepairRecord>>> GetRepairListAsync();

    Task<ResponseData<IEnumerable<RepairRecord>>>
        GetRepairsByEquipmentAsync(int equipmentId);

    Task<ResponseData<RepairRecord>>
        GetRepairByIdAsync(int id);

    Task<ResponseData<RepairRecord>>
        CreateRepairAsync(RepairRecord record);

    Task UpdateRepairAsync(
        int id,
        RepairRecord record);

    Task DeleteRepairAsync(int id);
}