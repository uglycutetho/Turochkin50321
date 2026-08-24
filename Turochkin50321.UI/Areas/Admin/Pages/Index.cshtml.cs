using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Turochkin50321.UI.Areas.Admin.Pages;

[Authorize(Policy = "admin")]
public class IndexModel : PageModel
{
    public void OnGet()
    {
    }
}