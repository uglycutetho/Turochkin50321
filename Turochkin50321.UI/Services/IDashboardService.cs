using Turochkin50321.Domain.Models.Dashboard;

namespace Turochkin50321.UI.Services;

public interface IDashboardService
{
    Task<DashboardSummary?> GetDashboardAsync();
}