using Microsoft.AspNetCore.Mvc;

namespace BackendFiorello.Controllers
{
    public class FlowerDetailController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
