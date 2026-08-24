using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turochkin50321.Domain.Entities;

public class Equipment
{
    public int Id { get; set; }

    // Модель оборудования
    public int EquipmentModelId { get; set; }
    public EquipmentModel? EquipmentModel { get; set; }

    // Серийный номер производителя
    public string SerialNumber { get; set; } = string.Empty;

    // Внутренний инвентарный номер
    public string? InventoryNumber { get; set; }

    // Текущий статус оборудования
    public int EquipmentStatusId { get; set; }
    public EquipmentStatus? EquipmentStatus { get; set; }

    // Дата поставки
    public DateTime? DeliveryDate { get; set; }

    // Дата ввода в эксплуатацию
    public DateTime? CommissioningDate { get; set; }

    // Текущее местонахождение оборудования
    public string? Location { get; set; }

    // Дополнительная информация
    public string? Notes { get; set; }
}
