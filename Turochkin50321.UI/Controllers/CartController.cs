using Microsoft.AspNetCore.Mvc;
using Turochkin50321.UI.Extensions;
using Turochkin50321.UI.Services;

namespace Turochkin50321.UI.Controllers;

public class CartController : Controller
{
    private readonly IProductService _productService;
    private Cart _cart;

    public CartController(IProductService productService)
    {
        _productService = productService;
    }

    public IActionResult Index()
    {
        _cart = HttpContext.Session.Get<Cart>("cart") ?? new Cart();
        return View(_cart.CartItems);
    }

    [Route("[controller]/add/{id:int}")]
    public async Task<IActionResult> Add(int id, string returnUrl)
    {
        var data = await _productService.GetProductByIdAsync(id);

        if (data.Success)
        {
            _cart = HttpContext.Session.Get<Cart>("cart") ?? new Cart();
            _cart.AddToCart(data.Data);

            HttpContext.Session.Set("cart", _cart);
        }

        return Redirect(returnUrl);
    }

    [Route("[controller]/remove/{id:int}")]
    public IActionResult Remove(int id)
    {
        _cart = HttpContext.Session.Get<Cart>("cart") ?? new Cart();
        _cart.RemoveItems(id);

        HttpContext.Session.Set("cart", _cart);

        return RedirectToAction("Index");
    }
}
