using Microsoft.AspNetCore.Mvc;

namespace demo.Controllers
{
    public class AptechController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Student()
        {
            return View();
        }
    }
}
