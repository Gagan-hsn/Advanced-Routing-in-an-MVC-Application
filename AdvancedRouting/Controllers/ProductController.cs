using Microsoft.AspNetCore.Mvc;

namespace AdvancedRoutingDemo.Controllers
{
    public class ProductsController : Controller
    {
        // /Products/{category}/{id}
        public IActionResult Details(string category, int id)
        {
            ViewData["Category"] = category;
            ViewData["ProductId"] = id;
            return View();
        }
    }
}
