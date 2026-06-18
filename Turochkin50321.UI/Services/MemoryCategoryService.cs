namespace Turochkin50321.UI.Services;

public class MemoryCategoryService : ICategoryService
{
    public Task<ResponseData<List<Category>>>
    GetCategoryListAsync()
    {
        var categories = new List<Category>
        {
            new Category {Id=1, Name="Стационарные",NormalizedName="stationary"},
            new Category {Id=2, Name="Мобильные", NormalizedName="mobile"},
            new Category {Id=3, Name="Аппараты КТ", NormalizedName="ct"},
            new Category {Id=4, Name="Маммографы", NormalizedName="mm"},
            new Category {Id=5, Name="Дентальные", NormalizedName="dental"},
            };
        var result = new ResponseData<List<Category>>() 
        {
            Data = categories,
            Success = true
        };

        return Task.FromResult(result);
    }
}
