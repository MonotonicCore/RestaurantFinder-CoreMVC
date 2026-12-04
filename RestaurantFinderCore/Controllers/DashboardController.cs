using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;
using System.Security.Claims;

namespace RestaurantFinderCore.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly RestaurantDB restaurantDB;

        public DashboardController(RestaurantDB restaurantDB)
        {
            this.restaurantDB = restaurantDB;
        }

        public IActionResult Index()
        {
            List<Restaurant> restaurants = new List<Restaurant>();

            if (User.IsInRole("Representative") &&
                int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int userID))
            {
                restaurants = restaurantDB.GetRestaurantsByRepresentative(userID);
            }

            return View(restaurants);
        }
    }
}