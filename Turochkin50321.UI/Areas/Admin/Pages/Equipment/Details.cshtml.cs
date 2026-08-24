using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Equipment;

public class DetailsModel : PageModel
{
    private readonly IEquipmentService _equipmentService;
    private readonly ILifecycleEventService _lifecycleEventService;

    public DetailsModel(
        IEquipmentService equipmentService,
        ILifecycleEventService lifecycleEventService)
    {
        _equipmentService = equipmentService;
        _lifecycleEventService = lifecycleEventService;
    }

    public Domain.Entities.Equipment Equipment { get; set; } = new();

    public List<LifecycleEvent> LifecycleEvents { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var equipmentResponse =
            await _equipmentService.GetEquipmentByIdAsync(id.Value);

        if (!equipmentResponse.Success ||
            equipmentResponse.Data == null)
        {
            return NotFound(
                equipmentResponse.ErrorMessage ??
                "Оборудование не найдено.");
        }

        Equipment = equipmentResponse.Data;

        var eventsResponse =
            await _lifecycleEventService.GetEventsByEquipmentAsync(id.Value);

        if (eventsResponse.Success &&
            eventsResponse.Data != null)
        {
            LifecycleEvents = eventsResponse.Data
                .OrderByDescending(e => e.EventDate)
                .ToList();
        }

        return Page();
    }
}