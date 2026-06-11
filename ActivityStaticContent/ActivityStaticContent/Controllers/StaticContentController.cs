using Microsoft.AspNetCore.Mvc;

namespace ActivityStaticContent.Controllers
{
    public class StaticContentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
