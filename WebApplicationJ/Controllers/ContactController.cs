using Microsoft.AspNetCore.Mvc;

namespace WebApplicationJ.Controllers
{
   
        public class ContactController : Controller
        {
            public IActionResult Index()
            {
                return View();
            }
        }
    }

