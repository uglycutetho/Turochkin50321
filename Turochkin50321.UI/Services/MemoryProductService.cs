using Microsoft.AspNetCore.Mvc;

namespace Turochkin50321.UI.Services;

public class MemoryProductService : IProductService
{
    private List<XRay> _xrays;
    private List<Category> _categories;
    private readonly IConfiguration _config;
    private readonly ICategoryService _categoryService;

    public MemoryProductService(IConfiguration config, ICategoryService categoryService)
    {
        _categories = categoryService.GetCategoryListAsync().Result.Data;
        _config = config;

        SetupData();
    }

    /// <summary>
    /// Инициализация списка аппаратов
    /// </summary>
    private void SetupData()
    {
        _xrays = new List<XRay>
        {
            new XRay
            {
                Id = 1,
                Name = "Philips DigitalDiagnost",
                Description = "Стационарный цифровой рентгеновский аппарат",
                Manufacturer = "Philips",
                Power = 65,
                Image = "Images/philips.jpg",
                CategoryId = _categories
                    .Find(c => c.NormalizedName.Equals("stationary"))!.Id
            },

            new XRay
            {
                Id = 2,
                Name = "Siemens Multix",
                Description = "Высокопроизводительный стационарный комплекс",
                Manufacturer = "Siemens",
                Power = 80,
                Image = "Images/siemens.jpg",
                CategoryId = _categories
                    .Find(c => c.NormalizedName.Equals("stationary"))!.Id
            },

            new XRay
            {
                Id = 3,
                Name = "Mobilett Mira",
                Description = "Передвижной палатный рентгеновский аппарат",
                Manufacturer = "Siemens",
                Power = 32,
                Image = "Images/mobilett.png",
                CategoryId = _categories
                    .Find(c => c.NormalizedName.Equals("mobile"))!.Id
            },

            new XRay
            {
                Id = 4,
                Name = "Revolution CT",
                Description = "Компьютерный томограф",
                Manufacturer = "GE Healthcare",
                Power = 100,
                Image = "Images/ct1.jpg",
                CategoryId = _categories
                    .Find(c => c.NormalizedName.Equals("ct"))!.Id
            },

            new XRay
            {
                Id = 5,
                Name = "Shimadzu MobileDaRt Evolution",
                Description = "Портативный мобильный рентген с цифровой обработкой",
                Manufacturer = "Shimadzu",
                Power = 28,
                Image = "Images/mobile2.jpg",
                CategoryId = _categories
                    .Find(c => c.NormalizedName.Equals("mobile"))!.Id
            },

            new XRay
            {
                Id = 6,
                Name = "Siemens Ysio Max",
                Description = "Премиальный стационарный рентген-аппарат",
                Manufacturer = "Siemens",
                Power = 90,
                Image = "Images/siemens2.jpg",
                CategoryId = _categories
                    .Find(c => c.NormalizedName.Equals("stationary"))!.Id
            },

            new XRay
            {
                Id = 7,
                Name = "Canon Aquilion PRIME SP",
                Description = "Многосрезовый КТ-сканер для диагностики",
                Manufacturer = "Canon Medical",
                Power = 110,
                Image = "Images/ct2.jpg",
                CategoryId = _categories
                    .Find(c => c.NormalizedName.Equals("ct"))!.Id
            },

            new XRay
            {
                Id = 8,
                Name = "Hologic Selenia Dimensions",
                Description = "Цифровой маммограф высокого разрешения для ранней диагностики",
                Manufacturer = "Hologic",
                Power = 45,
                Image = "Images/mammograph1.jpg",
                CategoryId = _categories
                    .Find(c => c.NormalizedName.Equals("mm"))!.Id
            },

            new XRay
            {
                Id = 9,
                Name = "Siemens Mammomat Inspiration",
                Description = "Современный маммограф с низкой дозой облучения",
                Manufacturer = "Siemens",
                Power = 50,
                Image = "Images/mammograph2.jpg",
                CategoryId = _categories
                    .Find(c => c.NormalizedName.Equals("mm"))!.Id
            },

            new XRay
            {
                Id = 10,
                Name = "Planmeca ProMax 3D",
                Description = "Дентальный 3D томограф для стоматологии",
                Manufacturer = "Planmeca",
                Power = 30,
                Image = "Images/dental1.jpg",
                CategoryId = _categories
                    .Find(c => c.NormalizedName.Equals("dental"))!.Id
            },

            new XRay
            {
                Id = 11,
                Name = "Carestream CS 8100",
                Description = "Компактный дентальный рентген-аппарат",
                Manufacturer = "Carestream",
                Power = 25,
                Image = "Images/dental2.jpg",
                CategoryId = _categories
                    .Find(c => c.NormalizedName.Equals("dental"))!.Id
            }

        };
    }

    public Task<ResponseData<ListModel<XRay>>> GetProductListAsync(
        string? categoryNormalizedName,
        int pageNo = 1)
    {
        ResponseData<ListModel<XRay>> result = new();

        int? categoryId = null;

        if (categoryNormalizedName != null)
            categoryId = _categories
                .Find(c => c.NormalizedName.Equals(categoryNormalizedName))
                ?.Id;

        var data = _xrays
            .Where(d => categoryId == null || d.CategoryId == categoryId)
            .ToList();

        int pageSize = _config.GetSection("ItemsPerPage").Get<int>();

        int totalPages =
            (int)Math.Ceiling(data.Count / (double)pageSize);

        var listData = new ListModel<XRay>()
        {
            Items = data
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToList(),

            CurrentPage = pageNo,
            TotalPages = totalPages
        };

        result.Data = listData;

        if (data.Count == 0)
        {
            result.Success = false;
            result.ErrorMessage = "Нет объектов выбранной категории";
        }

        return Task.FromResult(result);
    }

    public Task<ResponseData<XRay>> GetProductByIdAsync(int id)
    {
        var item = _xrays.FirstOrDefault(x => x.Id == id);

        return Task.FromResult(new ResponseData<XRay>
        {
            Data = item
        });
    }

    public Task DeleteProductAsync(int id)
    {
        var item = _xrays.FirstOrDefault(x => x.Id == id);

        if (item != null)
            _xrays.Remove(item);

        return Task.CompletedTask;
    }

    public Task<ResponseData<XRay>> CreateProductAsync(XRay product, IFormFile? formFile)
    {
        product.Id = _xrays.Max(x => x.Id) + 1;
        _xrays.Add(product);

        return Task.FromResult(new ResponseData<XRay>
        {
            Data = product
        });
    }

    public Task UpdateProductAsync(int id, XRay product, IFormFile? formFile)
    {
        var item = _xrays.FirstOrDefault(x => x.Id == id);

        if (item != null)
        {
            item.Name = product.Name;
            item.Description = product.Description;
            item.Manufacturer = product.Manufacturer;
            item.Power = product.Power;
            item.CategoryId = product.CategoryId;
            item.Image = product.Image;
        }

        return Task.CompletedTask;
    }
}
