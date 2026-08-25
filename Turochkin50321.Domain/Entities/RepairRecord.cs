using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turochkin50321.Domain.Entities;

public class RepairRecord
{
    public int Id { get; set; }

    public int EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }

    public DateTime RepairDate { get; set; }

    public string RepairType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string? WorkPerformed { get; set; }

    public string Result { get; set; } = string.Empty;

    public DateTime? CompletionDate { get; set; }

    public string? Technician { get; set; }

    public decimal? Cost { get; set; }

    public string? Notes { get; set; }

    // Статус оборудования до перевода в ремонт
    public int? PreviousEquipmentStatusId { get; set; }

    public EquipmentStatus? PreviousEquipmentStatus { get; set; }
}