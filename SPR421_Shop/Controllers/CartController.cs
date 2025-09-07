using Microsoft.AspNetCore.Mvc;

namespace SPR421_Shop.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
