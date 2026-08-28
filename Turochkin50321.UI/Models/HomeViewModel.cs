using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models.Dashboard;

namespace Turochkin50321.UI.Models;

public class HomeViewModel
{
    public DashboardSummary? Dashboard { get; set; }

    public List<Category> Categories { get; set; } = new();
}