using Microsoft.AspNetCore.Mvc;

namespace campus_companion.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
