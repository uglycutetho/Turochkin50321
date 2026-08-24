using System.Net.Http.Json;
using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Services;

public class ApiEquipmentStatusService(HttpClient http)
    : IEquipmentStatusService
{
    public async Task<ResponseData<IEnumerable<EquipmentStatus>>> GetStatusListAsync()
    {
        var response = await http.GetAsync(http.BaseAddress);

        if (response.IsSuccessStatusCode)
        {
            var statuses = await response.Content
                .ReadFromJsonAsync<IEnumerable<EquipmentStatus>>();

            return new ResponseData<IEnumerable<EquipmentStatus>>
            {
                Data = statuses ?? new List<EquipmentStatus>(),
                Success = true
            };
        }

        return new ResponseData<IEnumerable<EquipmentStatus>>
        {
            Success = false,
            ErrorMessage = "Ошибка получения списка статусов оборудования"
        };
    }

    public async Task<ResponseData<EquipmentStatus>> GetStatusByIdAsync(int id)
    {
        var response = await http.GetAsync(
            $"{http.BaseAddress!.ToString().TrimEnd('/')}/{id}");

        if (response.IsSuccessStatusCode)
        {
            var status = await response.Content
                .ReadFromJsonAsync<EquipmentStatus>();

            return new ResponseData<EquipmentStatus>
            {
                Data = status,
                Success = true
            };
        }

        return new ResponseData<EquipmentStatus>
        {
            Success = false,
            ErrorMessage = "Статус оборудования не найден"
        };
    }
}