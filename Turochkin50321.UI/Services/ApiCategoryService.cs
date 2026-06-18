namespace Turochkin50321.UI.Services
{
    public class ApiCategoryService : ICategoryService
    {
        private readonly HttpClient httpClient;

        public ApiCategoryService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var result = await httpClient.GetAsync(httpClient.BaseAddress);

            if (result.IsSuccessStatusCode)
            {
                return await result.Content.ReadFromJsonAsync<ResponseData<List<Category>>>();
            }

            return new ResponseData<List<Category>>
            {
                Success = false,
                ErrorMessage = "Ошибка чтения API"
            };
        }
    }
}
