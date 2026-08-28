using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Services;

public interface IEquipmentRequestService
{
    Task<ResponseData<IEnumerable<EquipmentRequest>>>
        GetRequestListAsync();

    Task<ResponseData<EquipmentRequest>>
        GetRequestByIdAsync(int id);

    Task<ResponseData<EquipmentRequest>>
        CreateRequestAsync(EquipmentRequest request);

    Task UpdateStatusAsync(
        int id,
        string status);

    Task DeleteRequestAsync(int id);
}