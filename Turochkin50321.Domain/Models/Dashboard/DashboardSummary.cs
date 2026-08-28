using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turochkin50321.Domain.Models.Dashboard;

public class DashboardSummary
{
    public int TotalEquipment { get; set; }

    public int OperatingEquipment { get; set; }

    public int RepairEquipment { get; set; }

    public int DecommissionedEquipment { get; set; }

    public List<DashboardMaintenanceItem> UpcomingMaintenance { get; set; }
        = new();

    public List<DashboardRepairItem> ActiveRepairs { get; set; }
        = new();

    public List<DashboardChartItem> EquipmentByStatus { get; set; }
        = new();

    public List<DashboardChartItem> EquipmentByManufacturer { get; set; }
        = new();
}
