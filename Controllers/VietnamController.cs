using Microsoft.AspNetCore.Mvc;

namespace demo.Controllers
{
    public class VietnamController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
