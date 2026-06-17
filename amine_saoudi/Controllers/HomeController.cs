using Microsoft.AspNetCore.Mvc;

namespace amine_saoudi.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
