using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Data;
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

        //Migrated from Project 2 Dashboard.aspx.cs
        public IActionResult Index()
        {
            if (User.IsInRole("Representative") &&
                int.TryParse(
                    User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                    out int userID))
            {
                ViewData["RestaurantID"] =
                    restaurantDB.GetRestaurantByRepresentative(userID);
            }

            return View();
        }
    }
}