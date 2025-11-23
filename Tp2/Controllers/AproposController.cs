using Microsoft.AspNetCore.Mvc;

namespace Tp2.Controllers
{
    public class AproposController : Controller
    {
        public IActionResult Apropos()
        {
            return View();
        }
    }
}
