using Microsoft.AspNetCore.Mvc;

namespace MGO_MVC.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
