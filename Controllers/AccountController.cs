using campus_companion.Models;
using Microsoft.AspNetCore.Mvc;

namespace campus_companion.Controllers
{
    public class AccountController : Controller
    {
        // GET: Login Page
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login Submit
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Username == "admin" && model.Password == "123")
                {
                    return RedirectToAction("Dashboard", "Home");
                }

                ViewBag.Error = "Invalid Username or Password";
            }

            return View(model);
        }
    }
}
