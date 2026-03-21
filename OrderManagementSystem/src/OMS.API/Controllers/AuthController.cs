using Microsoft.AspNetCore.Mvc;

namespace OMS.API.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
