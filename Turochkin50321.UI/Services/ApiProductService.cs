using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.Text.Json;
namespace Turochkin50321.UI.Services
{
    public class ApiProductService(HttpClient http) : IProductService
    {
        public async Task<ResponseData<EquipmentModel>> CreateProductAsync(EquipmentModel product, IFormFile?
 formFile)
        {
            var serializerOptions = new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            // Подготовить объект, возвращаемый методом
            var responseData = new ResponseData<EquipmentModel>();
            // Послать запрос к API для сохранения объекта
            var response = await http.PostAsJsonAsync(http.BaseAddress,
            product);
            if (!response.IsSuccessStatusCode)
            {
                responseData.Success = false;
                responseData.ErrorMessage = $"Не удалось создать объект:{ response.StatusCode}";
            return responseData;
            }
            // Если файл изображения передан клиентом
            if (formFile != null)
            {
                // получить созданный объект из ответа Api-сервиса
                var equipmentModel =
                    await response.Content.ReadFromJsonAsync<EquipmentModel>();
                // создать объект запроса
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri(
                        $"{http.BaseAddress.AbsoluteUri}/{equipmentModel.Id}"
                    )
                };
                // Создать контент типа multipart form-data
                var content = new MultipartFormDataContent();
                // создать потоковый контент из переданного файла
                var streamContent = new StreamContent(formFile.OpenReadStream());
                // добавить потоковый контент в общий контент по именем "image"
                content.Add(streamContent, "image", formFile.FileName);
                // поместить контент в запрос
                request.Content = content;
                // послать запрос к Api-сервису
                response = await http.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    responseData.Success = false;
                    responseData.ErrorMessage = $"Не удалось сохранить изображение:{ response.StatusCode}";
                }
            }
            return responseData;
        }

        public async Task DeleteProductAsync(int id)
        {
            if (http.BaseAddress == null)
                throw new Exception("BaseAddress is not configured");

            var response = await http.DeleteAsync(
                $"{http.BaseAddress.ToString().TrimEnd('/')}/{id}"
            );

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
        }


        public async Task<ResponseData<EquipmentModel>> GetProductByIdAsync(int id)
        {
            var response = await http.GetAsync($"{http.BaseAddress}/{id}");

            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<ResponseData<EquipmentModel>>();

            return new ResponseData<EquipmentModel>
            {
                Success = false,
                ErrorMessage = "Ошибка получения товара"
            };
        }

        public async Task<ResponseData<ListModel<EquipmentModel>>>
            GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
        {
            var uri = http.BaseAddress;

            var queryData = new Dictionary<string, string>();

            queryData.Add("pageNo", pageNo.ToString());

            if (!string.IsNullOrEmpty(categoryNormalizedName))
            {
                queryData.Add("category", categoryNormalizedName);
            }

            var query = QueryString.Create(queryData);

            var result = await http.GetAsync(uri + query.Value);

            if (result.IsSuccessStatusCode)
            {
                return await result.Content.ReadFromJsonAsync<ResponseData<ListModel<EquipmentModel>>>();
            }

            var response = new ResponseData<ListModel<EquipmentModel>>
            {
                Success = false,
                ErrorMessage = "Ошибка чтения API"
            };

            return response;
        }

        public async Task<ResponseData<IEnumerable<EquipmentModel>>> GetAllProductsAsync()
        {
            var url =
                $"{http.BaseAddress!.ToString().TrimEnd('/')}/all";

            var response = await http.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var models = await response.Content
                    .ReadFromJsonAsync<IEnumerable<EquipmentModel>>();

                return new ResponseData<IEnumerable<EquipmentModel>>
                {
                    Data = models ?? new List<EquipmentModel>(),
                    Success = true
                };
            }

            return new ResponseData<IEnumerable<EquipmentModel>>
            {
                Success = false,
                ErrorMessage = "Ошибка получения списка моделей оборудования"
            };
        }

        public async Task UpdateProductAsync(int id, EquipmentModel product, IFormFile? formFile)
        {
            var response = await http.PutAsJsonAsync($"{http.BaseAddress}/{id}", product);
        }
    }
}
