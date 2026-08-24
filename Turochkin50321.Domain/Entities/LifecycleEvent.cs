using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turochkin50321.Domain.Entities;

public class LifecycleEvent
{
    public int Id { get; set; }

    // Конкретный экземпляр оборудования
    public int EquipmentId { get; set; }

    public Equipment? Equipment { get; set; }

    // Дата и время события
    public DateTime EventDate { get; set; } = DateTime.Now;

    // Краткое название события
    public string EventType { get; set; } = string.Empty;

    // Подробное описание
    public string? Description { get; set; }

    // Статус оборудования после события
    public int? EquipmentStatusId { get; set; }

    public EquipmentStatus? EquipmentStatus { get; set; }
}
