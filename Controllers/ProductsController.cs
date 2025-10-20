using Microsoft.AspNetCore.Mvc;

namespace ASP_HW14.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Search(string? name, int? categoryId)
        {
            ViewData["Name"] = name;
            ViewData["CategoryId"] = categoryId;
            return View();
        }

        [Route("catalog/{category}/{page?}")]
        public IActionResult Category(string category, int? page)
        {
            ViewData["Category"] = category;
            ViewData["Page"] = page;
            return View();
        }

        [Route("catalog/{category}/{page?}")]
        public IActionResult CategoryWithSort(string category, int? page, string? sort)
        {
            ViewData["Category"] = category;
            ViewData["Page"] = page;
            ViewData["Sort"] = sort;
            return View();
        }
    }
}
