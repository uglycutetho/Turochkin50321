using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turochkin50321.Domain.Models.Dashboard;

public class DashboardMaintenanceItem
{
    public int EquipmentId { get; set; }

    public string InventoryNumber { get; set; } = string.Empty;

    public string EquipmentName { get; set; } = string.Empty;

    public DateTime NextMaintenanceDate { get; set; }
}
