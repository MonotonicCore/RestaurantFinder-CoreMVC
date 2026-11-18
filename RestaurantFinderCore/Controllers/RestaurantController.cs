using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;

namespace RestaurantFinderCore.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly RestaurantDB restaurantDB;

        public RestaurantController(RestaurantDB restaurantDB)
        {
            this.restaurantDB = restaurantDB;
        }

        public IActionResult Details(int id)
        {
            Restaurant restaurant = restaurantDB.GetRestaurantByID(id);

            if (restaurant == null)
            {
                return NotFound();
            }

            return View(restaurant);
        }
    }
}
