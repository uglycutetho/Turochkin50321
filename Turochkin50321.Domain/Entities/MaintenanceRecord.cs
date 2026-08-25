using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turochkin50321.Domain.Entities;

public class MaintenanceRecord
{
    public int Id { get; set; }

    // Конкретный аппарат, для которого проводится ТО
    public int EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }

    // Дата проведения технического обслуживания
    public DateTime MaintenanceDate { get; set; }

    // Вид технического обслуживания
    // Например: Плановое, Внеплановое, Профилактическое
    public string MaintenanceType { get; set; } = string.Empty;

    // Выполненные работы
    public string Description { get; set; } = string.Empty;

    // Результат технического обслуживания
    // Например: Исправно, Выявлена неисправность,
    // Требуется ремонт
    public string Result { get; set; } = string.Empty;

    // Дата следующего планового ТО
    public DateTime? NextMaintenanceDate { get; set; }

    // Ответственный специалист
    public string? Technician { get; set; }

    // Дополнительные примечания
    public string? Notes { get; set; }
}
