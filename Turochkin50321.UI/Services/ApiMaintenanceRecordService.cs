using System.Net.Http.Json;
using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Services;

public class ApiMaintenanceRecordService(HttpClient http)
    : IMaintenanceRecordService
{
    public async Task<ResponseData<IEnumerable<MaintenanceRecord>>>
        GetMaintenanceListAsync()
    {
        var response = await http.GetAsync(http.BaseAddress);

        if (response.IsSuccessStatusCode)
        {
            var records = await response.Content
                .ReadFromJsonAsync<IEnumerable<MaintenanceRecord>>();

            return new ResponseData<IEnumerable<MaintenanceRecord>>
            {
                Data = records ?? new List<MaintenanceRecord>(),
                Success = true
            };
        }

        return new ResponseData<IEnumerable<MaintenanceRecord>>
        {
            Success = false,
            ErrorMessage = "Ошибка получения списка технического обслуживания"
        };
    }

    public async Task<ResponseData<IEnumerable<MaintenanceRecord>>>
        GetMaintenanceByEquipmentAsync(int equipmentId)
    {
        var url =
            $"{http.BaseAddress!.ToString().TrimEnd('/')}/equipment/{equipmentId}";

        var response = await http.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            var records = await response.Content
                .ReadFromJsonAsync<IEnumerable<MaintenanceRecord>>();

            return new ResponseData<IEnumerable<MaintenanceRecord>>
            {
                Data = records ?? new List<MaintenanceRecord>(),
                Success = true
            };
        }

        return new ResponseData<IEnumerable<MaintenanceRecord>>
        {
            Success = false,
            ErrorMessage = "Ошибка получения истории технического обслуживания"
        };
    }

    public async Task<ResponseData<MaintenanceRecord>>
        GetMaintenanceByIdAsync(int id)
    {
        var url =
            $"{http.BaseAddress!.ToString().TrimEnd('/')}/{id}";

        var response = await http.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            var record = await response.Content
                .ReadFromJsonAsync<MaintenanceRecord>();

            return new ResponseData<MaintenanceRecord>
            {
                Data = record,
                Success = true
            };
        }

        return new ResponseData<MaintenanceRecord>
        {
            Success = false,
            ErrorMessage = "Запись технического обслуживания не найдена"
        };
    }

    public async Task<ResponseData<MaintenanceRecord>>
        CreateMaintenanceAsync(MaintenanceRecord record)
    {
        var response =
            await http.PostAsJsonAsync(http.BaseAddress, record);

        if (response.IsSuccessStatusCode)
        {
            var createdRecord = await response.Content
                .ReadFromJsonAsync<MaintenanceRecord>();

            return new ResponseData<MaintenanceRecord>
            {
                Data = createdRecord,
                Success = true
            };
        }

        var error =
            await response.Content.ReadAsStringAsync();

        return new ResponseData<MaintenanceRecord>
        {
            Success = false,
            ErrorMessage = error
        };
    }

    public async Task UpdateMaintenanceAsync(
        int id,
        MaintenanceRecord record)
    {
        var url =
            $"{http.BaseAddress!.ToString().TrimEnd('/')}/{id}";

        var response =
            await http.PutAsJsonAsync(url, record);

        if (!response.IsSuccessStatusCode)
        {
            var error =
                await response.Content.ReadAsStringAsync();

            throw new Exception(error);
        }
    }

    public async Task DeleteMaintenanceAsync(int id)
    {
        var url =
            $"{http.BaseAddress!.ToString().TrimEnd('/')}/{id}";

        var response =
            await http.DeleteAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            var error =
                await response.Content.ReadAsStringAsync();

            throw new Exception(error);
        }
    }
}