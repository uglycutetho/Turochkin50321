using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Turochkin50321.UI.Data;

namespace Turochkin50321.UI.Controllers
{
    public class ImageController(UserManager<ApplicationUser> um,
        IWebHostEnvironment env) : Controller
    {
        public async Task<IActionResult> GetAvatar()
        {
            var userId = um.GetUserId(User);
            var user = await um.FindByIdAsync(userId);

            if (user?.Avatar != null && user.Avatar.Length > 0)
            {
                return File(user.Avatar, "image/png");
            }

            var path = Path.Combine(env.WebRootPath, "Images", "default-profile-picture.png");
            return PhysicalFile(path, "image/png");
        }
    }
}
