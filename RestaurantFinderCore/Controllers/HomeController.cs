using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Models;
using System.Diagnostics;

using RestaurantFinderCore.Data;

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
            //List<Restaurant> restaurants = new List<Restaurant>();


            //// temp for testing data.
            //restaurants.Add(new Restaurant
            //{
            //    RestaurantID = 31,
            //    RestaurantName = "Test Restaurant",
            //    City = "Philadelphia",
            //    State = "PA"
            //});

            //List<Restaurant> restaurants = restaurantDB.SearchRestaurants(city, state, cuisines);
            List<RestaurantCardViewModel> restaurants = restaurantDB.SearchRestaurants(city, state, cuisines);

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
