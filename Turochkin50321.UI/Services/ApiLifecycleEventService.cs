using System.Net.Http.Json;
using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Services;

public class ApiLifecycleEventService(HttpClient http)
    : ILifecycleEventService
{
    public async Task<ResponseData<IEnumerable<LifecycleEvent>>>
        GetEventsByEquipmentAsync(int equipmentId)
    {
        var url =
            $"{http.BaseAddress!.ToString().TrimEnd('/')}/equipment/{equipmentId}";

        var response = await http.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            var events = await response.Content
                .ReadFromJsonAsync<IEnumerable<LifecycleEvent>>();

            return new ResponseData<IEnumerable<LifecycleEvent>>
            {
                Data = events ?? new List<LifecycleEvent>(),
                Success = true
            };
        }

        return new ResponseData<IEnumerable<LifecycleEvent>>
        {
            Success = false,
            ErrorMessage = "Не удалось получить историю жизненного цикла"
        };
    }
}