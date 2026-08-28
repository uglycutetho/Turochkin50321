using Microsoft.AspNetCore.Mvc;

namespace Turochkin50321.UI.Controllers;

public class ImageController(
    IWebHostEnvironment env) : Controller
{
    public IActionResult GetAvatar()
    {
        var path = Path.Combine(
            env.WebRootPath,
            "images",
            "default-profile-picture.png");

        return PhysicalFile(
            path,
            "image/png");
    }
}