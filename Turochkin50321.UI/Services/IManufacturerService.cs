using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Services;

public interface IManufacturerService
{
    Task<ResponseData<IEnumerable<Manufacturer>>> GetManufacturerListAsync();

    Task<ResponseData<Manufacturer>> GetManufacturerByIdAsync(int id);
}