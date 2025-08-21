using Microsoft.AspNetCore.Mvc;

namespace AdvancedRoutingDemo.Controllers
{
    public class DashboardController : Controller
    {
        // Dynamic: /Dashboard?role=admin or /Dashboard?role=user
        public IActionResult Index(string role)
        {
            if (role == "admin")
                return RedirectToAction("AdminDashboard");
            else
                return RedirectToAction("UserDashboard");
        }

        public IActionResult AdminDashboard()
        {
            ViewData["Message"] = "Welcome, Admin!";
            return View();
        }

        public IActionResult UserDashboard()
        {
            ViewData["Message"] = "Welcome, User!";
            return View();
        }
    }
}
