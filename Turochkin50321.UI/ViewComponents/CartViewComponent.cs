using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Turochkin50321.UI.Extensions;

namespace Turochkin50321.UI.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var cart = HttpContext.Session.Get<Cart>("cart") ?? new Cart();
            return View(cart);
        }
    }
}
