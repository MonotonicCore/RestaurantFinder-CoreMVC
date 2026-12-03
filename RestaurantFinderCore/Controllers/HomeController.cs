using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Models;
using System.Diagnostics;

using RestaurantFinderCore.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RestaurantFinderCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        // list data object here, with the corresponding constructor denpendency injection ( and argument )
        private readonly RestaurantDB restaurantDB;
        public HomeController(ILogger<HomeController> logger, RestaurantDB restaurantDB)
        {
            _logger = logger;
            this.restaurantDB = restaurantDB;
        }

        public IActionResult MainPage(string city = "", string state = "", string cuisines = "")
        {
            city = city?.Trim() ?? "";
            state = state?.Trim() ?? "";
            cuisines = cuisines?.Trim() ?? "";

            ViewBag.City = city;
            ViewBag.State = state;

            ViewBag.Cuisines = new SelectList(
                restaurantDB.GetCuisines(),
                cuisines
            );

            List<RestaurantCardViewModel> restaurants = restaurantDB.SearchRestaurants(city, state, cuisines);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_RestaurantList", restaurants);
            }

            return View(restaurants);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}
