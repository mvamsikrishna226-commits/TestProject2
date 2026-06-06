using Microsoft.AspNetCore.Mvc;

namespace TestProject2.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
