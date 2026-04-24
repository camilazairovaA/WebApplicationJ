using Microsoft.AspNetCore.Mvc;

namespace WebApplicationJ.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
