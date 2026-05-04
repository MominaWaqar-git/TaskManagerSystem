using Microsoft.AspNetCore.Mvc;

namespace TaskManagerSystem.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}