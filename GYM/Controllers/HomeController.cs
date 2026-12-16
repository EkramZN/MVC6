using Microsoft.AspNetCore.Mvc;

namespace GYM.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
