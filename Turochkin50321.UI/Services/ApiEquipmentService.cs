using System.Net.Http.Json;
using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Services;

public class ApiEquipmentService(HttpClient http) : IEquipmentService
{
    public async Task<ResponseData<ListModel<Equipment>>> GetEquipmentListAsync(
    string? search = null,
    int? statusId = null,
    int? manufacturerId = null,
    int? categoryId = null,
    int pageNo = 1,
    int pageSize = 5)
    {
        var baseUrl =
            http.BaseAddress!.ToString().TrimEnd('/');

        var queryParameters = new List<string>
    {
        $"pageNo={pageNo}",
        $"pageSize={pageSize}"
    };

        if (!string.IsNullOrWhiteSpace(search))
        {
            queryParameters.Add(
                $"search={Uri.EscapeDataString(search)}");
        }

        if (statusId.HasValue)
        {
            queryParameters.Add(
                $"statusId={statusId.Value}");
        }

        if (manufacturerId.HasValue)
        {
            queryParameters.Add(
                $"manufacturerId={manufacturerId.Value}");
        }

        if (categoryId.HasValue)
        {
            queryParameters.Add(
                $"categoryId={categoryId.Value}");
        }

        var url =
            baseUrl + "?" + string.Join("&", queryParameters);

        var response =
            await http.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            return await response.Content
                .ReadFromJsonAsync<ResponseData<ListModel<Equipment>>>()
                ?? new ResponseData<ListModel<Equipment>>
                {
                    Success = false,
                    ErrorMessage = "Пустой ответ API"
                };
        }

        return new ResponseData<ListModel<Equipment>>
        {
            Success = false,
            ErrorMessage = "Ошибка получения списка оборудования"
        };
    }

    public async Task<ResponseData<Equipment>> GetEquipmentByIdAsync(int id)
    {
        var response = await http.GetAsync(
            $"{http.BaseAddress!.ToString().TrimEnd('/')}/{id}");

        if (response.IsSuccessStatusCode)
        {
            var equipment =
                await response.Content
                    .ReadFromJsonAsync<Equipment>();

            return new ResponseData<Equipment>
            {
                Data = equipment,
                Success = true
            };
        }

        return new ResponseData<Equipment>
        {
            Success = false,
            ErrorMessage = "Оборудование не найдено"
        };
    }

    public async Task<ResponseData<Equipment>> CreateEquipmentAsync(
        Equipment equipment)
    {
        var response =
            await http.PostAsJsonAsync(http.BaseAddress, equipment);

        if (response.IsSuccessStatusCode)
        {
            var createdEquipment =
                await response.Content
                    .ReadFromJsonAsync<Equipment>();

            return new ResponseData<Equipment>
            {
                Data = createdEquipment,
                Success = true
            };
        }

        var error = await response.Content.ReadAsStringAsync();

        return new ResponseData<Equipment>
        {
            Success = false,
            ErrorMessage = error
        };
    }

    public async Task UpdateEquipmentAsync(
        int id,
        Equipment equipment)
    {
        var response =
            await http.PutAsJsonAsync(
                $"{http.BaseAddress!.ToString().TrimEnd('/')}/{id}",
                equipment);

        if (!response.IsSuccessStatusCode)
        {
            var error =
                await response.Content.ReadAsStringAsync();

            throw new Exception(error);
        }
    }

    public async Task DecommissionEquipmentAsync(int id)
    {
        var response = await http.PostAsync(
            $"{http.BaseAddress!.ToString().TrimEnd('/')}/{id}/decommission",
            null);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }

    public async Task DeleteEquipmentAsync(int id)
    {
        var response =
            await http.DeleteAsync(
                $"{http.BaseAddress!.ToString().TrimEnd('/')}/{id}");

        if (!response.IsSuccessStatusCode)
        {
            var error =
                await response.Content.ReadAsStringAsync();

            throw new Exception(error);
        }
    }
}