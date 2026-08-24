using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turochkin50321.Domain.Entities;

public class EquipmentStatus
{
    public int Id { get; set; }

    // Название статуса
    public string Name { get; set; } = string.Empty;

    // Описание статуса
    public string? Description { get; set; }

    // Определяет, доступен ли статус для выбора
    public bool IsActive { get; set; } = true;
}
