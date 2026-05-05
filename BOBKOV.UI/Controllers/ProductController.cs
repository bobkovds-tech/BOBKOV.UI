using Microsoft.AspNetCore.Mvc;

namespace BOBKOV.UI.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}