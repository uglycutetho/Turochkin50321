using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Services;

public interface IEquipmentService
{
    // Получить список всех конкретных аппаратов
    Task<ResponseData<IEnumerable<Equipment>>> GetEquipmentListAsync();

    // Получить конкретный аппарат по Id
    Task<ResponseData<Equipment>> GetEquipmentByIdAsync(int id);

    // Создать аппарат
    Task<ResponseData<Equipment>> CreateEquipmentAsync(Equipment equipment);

    // Изменить аппарат
    Task UpdateEquipmentAsync(int id, Equipment equipment);

    Task DecommissionEquipmentAsync(int id);

    // Удалить аппарат
    Task DeleteEquipmentAsync(int id);
}
