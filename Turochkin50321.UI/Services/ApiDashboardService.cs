using System.Net.Http.Json;
using Turochkin50321.Domain.Models.Dashboard;

namespace Turochkin50321.UI.Services;

public class ApiDashboardService(HttpClient http)
    : IDashboardService
{
    public async Task<DashboardSummary?> GetDashboardAsync()
    {
        var response = await http.GetAsync(http.BaseAddress);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content
            .ReadFromJsonAsync<DashboardSummary>();
    }
}