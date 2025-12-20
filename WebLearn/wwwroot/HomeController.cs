using Microsoft.AspNetCore.Mvc;

namespace WebLearn.wwwroot
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
