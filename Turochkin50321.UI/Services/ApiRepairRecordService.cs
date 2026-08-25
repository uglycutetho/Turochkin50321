using System.Net.Http.Json;
using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Services;

public class ApiRepairRecordService(HttpClient http)
    : IRepairRecordService
{
    public async Task<ResponseData<IEnumerable<RepairRecord>>>
        GetRepairListAsync()
    {
        var response = await http.GetAsync(http.BaseAddress);

        if (response.IsSuccessStatusCode)
        {
            var records = await response.Content
                .ReadFromJsonAsync<IEnumerable<RepairRecord>>();

            return new ResponseData<IEnumerable<RepairRecord>>
            {
                Data = records ?? new List<RepairRecord>(),
                Success = true
            };
        }

        return new ResponseData<IEnumerable<RepairRecord>>
        {
            Success = false,
            ErrorMessage = "Ошибка получения списка ремонтов"
        };
    }

    public async Task<ResponseData<IEnumerable<RepairRecord>>>
        GetRepairsByEquipmentAsync(int equipmentId)
    {
        var url =
            $"{http.BaseAddress!.ToString().TrimEnd('/')}/equipment/{equipmentId}";

        var response = await http.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            var records = await response.Content
                .ReadFromJsonAsync<IEnumerable<RepairRecord>>();

            return new ResponseData<IEnumerable<RepairRecord>>
            {
                Data = records ?? new List<RepairRecord>(),
                Success = true
            };
        }

        return new ResponseData<IEnumerable<RepairRecord>>
        {
            Success = false,
            ErrorMessage = "Ошибка получения истории ремонтов оборудования"
        };
    }

    public async Task<ResponseData<RepairRecord>>
        GetRepairByIdAsync(int id)
    {
        var url =
            $"{http.BaseAddress!.ToString().TrimEnd('/')}/{id}";

        var response = await http.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            var record = await response.Content
                .ReadFromJsonAsync<RepairRecord>();

            return new ResponseData<RepairRecord>
            {
                Data = record,
                Success = true
            };
        }

        return new ResponseData<RepairRecord>
        {
            Success = false,
            ErrorMessage = "Запись ремонта не найдена"
        };
    }

    public async Task<ResponseData<RepairRecord>>
        CreateRepairAsync(RepairRecord record)
    {
        var response =
            await http.PostAsJsonAsync(http.BaseAddress, record);

        if (response.IsSuccessStatusCode)
        {
            var createdRecord = await response.Content
                .ReadFromJsonAsync<RepairRecord>();

            return new ResponseData<RepairRecord>
            {
                Data = createdRecord,
                Success = true
            };
        }

        var error =
            await response.Content.ReadAsStringAsync();

        return new ResponseData<RepairRecord>
        {
            Success = false,
            ErrorMessage = error
        };
    }

    public async Task UpdateRepairAsync(
        int id,
        RepairRecord record)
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

    public async Task DeleteRepairAsync(int id)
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