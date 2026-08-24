using Microsoft.AspNetCore.Mvc.RazorPages;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Equipment;

public class IndexModel : PageModel
{
    private readonly IEquipmentService _equipmentService;

    public IndexModel(IEquipmentService equipmentService)
    {
        _equipmentService = equipmentService;
    }

    public IEnumerable<Domain.Entities.Equipment> Equipments { get; set; }
        = new List<Domain.Entities.Equipment>();

    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        var response =
            await _equipmentService.GetEquipmentListAsync();

        if (response.Success && response.Data != null)
        {
            Equipments = response.Data;
        }
        else
        {
            ErrorMessage =
                response.ErrorMessage ?? "Ќе удалось получить список оборудовани€.";
        }
    }
}