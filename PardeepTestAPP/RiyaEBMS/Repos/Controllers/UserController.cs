using Microsoft.AspNetCore.Mvc;

namespace RiyaEBMS.Repos.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

