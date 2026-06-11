using Microsoft.AspNetCore.Mvc;

namespace RiyaEBMS.Repos.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

