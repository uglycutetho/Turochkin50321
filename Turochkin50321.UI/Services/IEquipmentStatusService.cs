using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Services;

public interface IEquipmentStatusService
{
    Task<ResponseData<IEnumerable<EquipmentStatus>>> GetStatusListAsync();

    Task<ResponseData<EquipmentStatus>> GetStatusByIdAsync(int id);
}