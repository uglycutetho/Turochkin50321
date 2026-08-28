using Microsoft.AspNetCore.Mvc.RazorPages;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Requests;

public class IndexModel : PageModel
{
    private readonly IEquipmentRequestService _requestService;

    public IndexModel(
        IEquipmentRequestService requestService)
    {
        _requestService = requestService;
    }

    public IEnumerable<EquipmentRequest> Requests { get; set; }
        = new List<EquipmentRequest>();

    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        var response =
            await _requestService.GetRequestListAsync();

        if (response.Success &&
            response.Data != null)
        {
            Requests = response.Data
                .Where(r => r.Status != "Закрыта")
                .OrderByDescending(r => r.CreatedDate)
                .ToList();
        }
        else
        {
            ErrorMessage =
                response.ErrorMessage
                ?? "Не удалось получить список заявок.";
        }
    }
}