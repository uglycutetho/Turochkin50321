using Microsoft.AspNetCore.Mvc;
using Turochkin50321.UI.Extensions;
using Turochkin50321.UI.Models;
using Turochkin50321.UI.Services;
using Turochkin50321.Domain.Entities;
using Turochkin50321.UI.Models;

namespace Turochkin50321.UI.Controllers;

public class CartController : Controller
{
    private readonly IProductService _productService;
    private readonly IEquipmentRequestService _requestService;

    private Cart _cart;

    public CartController(
        IProductService productService,
        IEquipmentRequestService requestService)
    {
        _productService = productService;
        _requestService = requestService;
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

    [HttpGet]
    public IActionResult Checkout()
    {
        _cart =
            HttpContext.Session.Get<Cart>("cart")
            ?? new Cart();

        var model = new EquipmentRequestViewModel
        {
            Email = User.Identity?.Name ?? string.Empty,
            CartItems = _cart.CartItems
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(
    EquipmentRequestViewModel model)
    {
        _cart =
            HttpContext.Session.Get<Cart>("cart")
            ?? new Cart();

        model.CartItems = _cart.CartItems;


        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var request = new EquipmentRequest
        {
            UserEmail =
                User.Identity?.Name,

            Organization =
                model.Organization,

            ContactPerson =
                model.ContactPerson,

            Phone =
                model.Phone,

            Email =
                model.Email,

            Comment =
                model.Comment,

            Items =
                _cart.CartItems.Values
                    .Select(item =>
                        new EquipmentRequestItem
                        {
                            EquipmentModelId =
                                item.Item.Id,

                            EquipmentModelName =
                                item.Item.Name,

                            Quantity =
                                item.Qty
                        })
                    .ToList()
        };

        var response =
            await _requestService
                .CreateRequestAsync(request);

        if (!response.Success)
        {
            ModelState.AddModelError(
                string.Empty,
                response.ErrorMessage
                ?? "Не удалось отправить заявку.");

            return View(model);
        }

        _cart.ClearAll();

        HttpContext.Session.Set(
            "cart",
            _cart);

        TempData["SuccessMessage"] =
            "Заявка успешно отправлена.";

        return RedirectToAction(nameof(Index));
    }
}
