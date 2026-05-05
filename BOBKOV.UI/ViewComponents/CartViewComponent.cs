using Microsoft.AspNetCore.Mvc;

namespace BOBKOV.UI.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            ViewData["total"] = 100.5;
            return View();
        }
    }
}