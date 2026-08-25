using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Equipment;

public class IndexModel : PageModel
{
    private readonly IEquipmentService _equipmentService;
    private readonly IEquipmentStatusService _equipmentStatusService;
    private readonly IManufacturerService _manufacturerService;
    private readonly ICategoryService _categoryService;

    public IndexModel(
        IEquipmentService equipmentService,
        IEquipmentStatusService equipmentStatusService,
        IManufacturerService manufacturerService,
        ICategoryService categoryService)
    {
        _equipmentService = equipmentService;
        _equipmentStatusService = equipmentStatusService;
        _manufacturerService = manufacturerService;
        _categoryService = categoryService;
    }

    public IEnumerable<Domain.Entities.Equipment> Equipments { get; set; }
        = new List<Domain.Entities.Equipment>();

    public List<SelectListItem> EquipmentStatuses { get; set; } = new();

    public List<SelectListItem> Manufacturers { get; set; } = new();

    public List<SelectListItem> Categories { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? StatusId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? ManufacturerId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageNo { get; set; } = 1;

    public int CurrentPage { get; set; } = 1;

    public int TotalPages { get; set; } = 1;

    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        // Загружаем данные для выпадающих списков
        await LoadStatusesAsync();
        await LoadManufacturersAsync();
        await LoadCategoriesAsync();

        // Получаем список оборудования с учётом всех фильтров
        var response =
            await _equipmentService.GetEquipmentListAsync(
                Search,
                StatusId,
                ManufacturerId,
                CategoryId,
                PageNo,
                5);

        if (response.Success &&
            response.Data != null)
        {
            Equipments = response.Data.Items;
            CurrentPage = response.Data.CurrentPage;
            TotalPages = response.Data.TotalPages;
        }
        else
        {
            ErrorMessage =
                response.ErrorMessage ??
                "Не удалось получить список оборудования.";
        }
    }

    private async Task LoadStatusesAsync()
    {
        var response =
            await _equipmentStatusService.GetStatusListAsync();

        if (response.Success &&
            response.Data != null)
        {
            EquipmentStatuses = response.Data
                .Select(status => new SelectListItem
                {
                    Value = status.Id.ToString(),
                    Text = status.Name,
                    Selected = StatusId == status.Id
                })
                .ToList();
        }
    }

    private async Task LoadManufacturersAsync()
    {
        var response =
            await _manufacturerService.GetManufacturerListAsync();

        if (response.Success &&
            response.Data != null)
        {
            Manufacturers = response.Data
                .OrderBy(manufacturer => manufacturer.Name)
                .Select(manufacturer => new SelectListItem
                {
                    Value = manufacturer.Id.ToString(),
                    Text = manufacturer.Name,
                    Selected = ManufacturerId == manufacturer.Id
                })
                .ToList();
        }
    }

    private async Task LoadCategoriesAsync()
    {
        var response =
            await _categoryService.GetCategoryListAsync();

        if (response.Success &&
            response.Data != null)
        {
            Categories = response.Data
                .OrderBy(category => category.Name)
                .Select(category => new SelectListItem
                {
                    Value = category.Id.ToString(),
                    Text = category.Name,
                    Selected = CategoryId == category.Id
                })
                .ToList();
        }
    }
}