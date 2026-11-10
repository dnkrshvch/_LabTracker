using Microsoft.AspNetCore.Mvc;

namespace Web1_Laboratornaya.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
