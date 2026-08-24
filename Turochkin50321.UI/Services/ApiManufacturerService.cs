using System.Net.Http.Json;
using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Services;

public class ApiManufacturerService(HttpClient http) : IManufacturerService
{
    public async Task<ResponseData<IEnumerable<Manufacturer>>> GetManufacturerListAsync()
    {
        var response = await http.GetAsync(http.BaseAddress);

        if (response.IsSuccessStatusCode)
        {
            var result =
                await response.Content
                    .ReadFromJsonAsync<IEnumerable<Manufacturer>>();

            return new ResponseData<IEnumerable<Manufacturer>>
            {
                Data = result ?? new List<Manufacturer>(),
                Success = true
            };
        }

        return new ResponseData<IEnumerable<Manufacturer>>
        {
            Success = false,
            ErrorMessage = "Ошибка получения списка производителей"
        };
    }

    public async Task<ResponseData<Manufacturer>> GetManufacturerByIdAsync(int id)
    {
        var response =
            await http.GetAsync(
                $"{http.BaseAddress!.ToString().TrimEnd('/')}/{id}"
            );

        if (response.IsSuccessStatusCode)
        {
            var result =
                await response.Content
                    .ReadFromJsonAsync<Manufacturer>();

            return new ResponseData<Manufacturer>
            {
                Data = result,
                Success = true
            };
        }

        return new ResponseData<Manufacturer>
        {
            Success = false,
            ErrorMessage = "Производитель не найден"
        };
    }
}