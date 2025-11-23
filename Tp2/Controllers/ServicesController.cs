using Microsoft.AspNetCore.Mvc;

namespace Tp2.Controllers
{
    public class ServicesController : Controller
    {
        public IActionResult Services()
        {
            return View();
        }
    }
}
