using Microsoft.AspNetCore.Mvc;

namespace AdvancedRoutingDemo.Controllers
{
    public class UsersController : Controller
    {
        // /Users/{username}/Orders
        public IActionResult Orders(string username)
        {
            ViewData["Username"] = username;
            return View();
        }
    }
}
