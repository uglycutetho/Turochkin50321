using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Services;

public class ApiEquipmentRequestService(HttpClient http)
    : IEquipmentRequestService
{
    public async Task<ResponseData<IEnumerable<EquipmentRequest>>>
        GetRequestListAsync()
    {
        var response =
            await http.GetAsync(http.BaseAddress);

        if (response.IsSuccessStatusCode)
        {
            var requests =
                await response.Content
                    .ReadFromJsonAsync<IEnumerable<EquipmentRequest>>();

            return new ResponseData<IEnumerable<EquipmentRequest>>
            {
                Success = true,
                Data = requests ?? new List<EquipmentRequest>()
            };
        }

        var error =
            await response.Content.ReadAsStringAsync();

        return new ResponseData<IEnumerable<EquipmentRequest>>
        {
            Success = false,
            ErrorMessage =
                string.IsNullOrWhiteSpace(error)
                    ? "Ошибка получения списка заявок."
                    : error
        };
    }


    public async Task<ResponseData<EquipmentRequest>>
        GetRequestByIdAsync(int id)
    {
        var url =
            $"{http.BaseAddress!.ToString().TrimEnd('/')}/{id}";

        var response =
            await http.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            var request =
                await response.Content
                    .ReadFromJsonAsync<EquipmentRequest>();

            return new ResponseData<EquipmentRequest>
            {
                Success = true,
                Data = request
            };
        }

        var error =
            await response.Content.ReadAsStringAsync();

        return new ResponseData<EquipmentRequest>
        {
            Success = false,
            ErrorMessage =
                string.IsNullOrWhiteSpace(error)
                    ? "Заявка не найдена."
                    : error
        };
    }


    public async Task<ResponseData<EquipmentRequest>>
        CreateRequestAsync(EquipmentRequest request)
    {
        var response =
            await http.PostAsJsonAsync(
                http.BaseAddress,
                request);

        if (response.IsSuccessStatusCode)
        {
            var createdRequest =
                await response.Content
                    .ReadFromJsonAsync<EquipmentRequest>();

            return new ResponseData<EquipmentRequest>
            {
                Success = true,
                Data = createdRequest
            };
        }

        var error =
            await response.Content.ReadAsStringAsync();

        return new ResponseData<EquipmentRequest>
        {
            Success = false,
            ErrorMessage =
                string.IsNullOrWhiteSpace(error)
                    ? "Не удалось отправить заявку."
                    : error
        };
    }


    public async Task UpdateStatusAsync(
        int id,
        string status)
    {
        var url =
            $"{http.BaseAddress!.ToString().TrimEnd('/')}/{id}/status";

        /*
         * API ожидает [FromBody] string,
         * поэтому тело запроса должно быть JSON-строкой:
         *
         * "В обработке"
         *
         * а не:
         * { "status": "В обработке" }
         */
        var json =
            JsonSerializer.Serialize(status);

        using var content =
            new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

        var response =
            await http.PutAsync(
                url,
                content);

        if (!response.IsSuccessStatusCode)
        {
            var error =
                await response.Content.ReadAsStringAsync();

            throw new Exception(
                string.IsNullOrWhiteSpace(error)
                    ? "Не удалось изменить статус заявки."
                    : error);
        }
    }


    public async Task DeleteRequestAsync(int id)
    {
        var url =
            $"{http.BaseAddress!.ToString().TrimEnd('/')}/{id}";

        var response =
            await http.DeleteAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            var error =
                await response.Content.ReadAsStringAsync();

            throw new Exception(
                string.IsNullOrWhiteSpace(error)
                    ? "Не удалось удалить заявку."
                    : error);
        }
    }
}