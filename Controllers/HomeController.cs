using Microsoft.AspNetCore.Mvc;

namespace ASP_HW14.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index(int? id)
        {
            ViewData["Id"] = id;
            return View();
        }
    }
}
