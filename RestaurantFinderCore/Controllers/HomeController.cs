using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Models;
using System.Diagnostics;

namespace RestaurantFinderCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult MainPage()
        {
            List<Restaurant> restaurants = new List<Restaurant>();


            // temp for testing data.
            restaurants.Add(new Restaurant
            {
                RestaurantID = 31,
                RestaurantName = "Test Restaurant",
                City = "Philadelphia",
                State = "PA"
            });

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
