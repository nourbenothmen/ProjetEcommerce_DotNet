using Microsoft.AspNetCore.Mvc;

namespace Tp2.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Contact()
        {
            return View();
        }
    }
}
