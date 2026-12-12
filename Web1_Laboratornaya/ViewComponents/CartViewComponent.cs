using Microsoft.AspNetCore.Mvc;
using Web1_Laboratornaya.Domain.Models;
using Web1_Laboratornaya.Extensions;

namespace Web1_Laboratornaya.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var cart = HttpContext.Session.Get<Cart>("cart");
            return View(cart);
        }
    }
}