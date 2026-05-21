using Microsoft.AspNetCore.Mvc;

namespace EsportStatSystem.Controllers
{
    public class InfoController : Controller
    {
        public IActionResult ComingSoon()
        {
            return View();
        }
    }
}