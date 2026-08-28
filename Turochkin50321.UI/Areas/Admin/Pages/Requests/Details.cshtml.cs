using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Areas.Admin.Pages.Requests;

public class DetailsModel : PageModel
{
    private readonly IEquipmentRequestService _requestService;

    public DetailsModel(
        IEquipmentRequestService requestService)
    {
        _requestService = requestService;
    }

    public EquipmentRequest RequestData { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var response =
            await _requestService.GetRequestByIdAsync(id);

        if (!response.Success ||
            response.Data == null)
        {
            return NotFound(
                response.ErrorMessage
                ?? "Заявка не найдена.");
        }

        RequestData = response.Data;

        return Page();
    }


    public async Task<IActionResult> OnPostCloseAsync(int id)
    {
        try
        {
            await _requestService.UpdateStatusAsync(
                id,
                "Закрыта");

            TempData["SuccessMessage"] =
                "Заявка успешно закрыта.";

            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;

            var response =
                await _requestService.GetRequestByIdAsync(id);

            if (response.Success &&
                response.Data != null)
            {
                RequestData = response.Data;
            }

            return Page();
        }
    }
}