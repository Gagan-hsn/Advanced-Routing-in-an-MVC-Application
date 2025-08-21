using Microsoft.AspNetCore.Mvc;

namespace AdvancedRoutingDemo.Controllers
{
    public class DocsController : Controller
    {
        // /Docs/{docId:guid}
        public IActionResult Details(Guid docId)
        {
            ViewData["DocId"] = docId;
            return View();
        }
    }
}
