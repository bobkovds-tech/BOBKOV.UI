using BOBKOV.UI.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace BOBKOV.UI.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var cart = HttpContext.Session.Get<Cart>("cart");
            return View(cart); ;
        }
    }
}