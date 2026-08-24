using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Services;

public interface ILifecycleEventService
{
    Task<ResponseData<IEnumerable<LifecycleEvent>>>
        GetEventsByEquipmentAsync(int equipmentId);
}