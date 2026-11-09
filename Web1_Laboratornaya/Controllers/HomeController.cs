using Microsoft.AspNetCore.Mvc;

namespace Web1_Laboratornaya.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}