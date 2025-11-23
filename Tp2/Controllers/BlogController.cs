using Microsoft.AspNetCore.Mvc;

namespace Tp2.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Blog()
        {
            return View();
        }
    }
}
