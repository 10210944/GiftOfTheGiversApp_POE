using Microsoft.AspNetCore.Mvc;

namespace GiftOfTheGiversApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
