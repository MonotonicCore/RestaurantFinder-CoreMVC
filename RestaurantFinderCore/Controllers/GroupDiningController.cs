using Microsoft.AspNetCore.Mvc;

namespace RestaurantFinderCore.Controllers
{
    public class GroupDiningController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
