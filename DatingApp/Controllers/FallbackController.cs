using Microsoft.AspNetCore.Mvc;

namespace DatingApp.Controllers
{
    public class FallbackController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
