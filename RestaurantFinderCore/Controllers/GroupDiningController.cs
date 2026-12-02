using Microsoft.AspNetCore.Mvc;

namespace RestaurantFinderCore.Controllers
{
    public class GroupDiningController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult CreateRoomPage()
        {
            return View();
        }

        public IActionResult JoinCodePage()
        {
            return View();
        }
        public IActionResult RoomPage()
        {
            return View();
        }

    }
}
