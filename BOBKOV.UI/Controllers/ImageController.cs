using BOBKOV.UI.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BOBKOV.UI.Controllers
{
    public class ImageController(UserManager<ApplicationUser> userManager, IWebHostEnvironment env) : Controller
    {
        public async Task<IActionResult> GetAvatar()
        {
            var user = await userManager.FindByNameAsync(User.Identity.Name);
            if (user == null)
            {
                return NotFound();
            }

            // Отключаем кэширование для этой картинки
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            if (user.Avatar != null && user.Avatar.Length > 0)
                return File(user.Avatar, "image/png");

            var root = env.WebRootPath;
            var imagePath = Path.Combine(root, "Images", "default-profile-picture.png");
            return PhysicalFile(imagePath, "image/png");
        }
    }
}
