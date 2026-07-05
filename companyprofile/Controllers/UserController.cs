using Microsoft.AspNetCore.Mvc;

namespace companyprofile.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Profile()
        {
            return View();
        }
        public IActionResult Settings()
        {
            return View();
        }
    }
}
