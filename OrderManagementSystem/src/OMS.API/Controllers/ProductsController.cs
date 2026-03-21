using Microsoft.AspNetCore.Mvc;

namespace OMS.API.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
