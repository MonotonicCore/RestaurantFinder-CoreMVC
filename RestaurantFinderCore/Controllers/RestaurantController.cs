using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;
using System.Net.Http.Json;
using System.Security.Claims;

namespace RestaurantFinderCore.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly RestaurantDB restaurantDB;
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IConfiguration configuration;

        public RestaurantController(
            RestaurantDB restaurantDB,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            this.restaurantDB = restaurantDB;
            this.httpClientFactory = httpClientFactory;
            this.configuration = configuration;
        }

        public async Task<IActionResult> Details(int id)
        {
            Restaurant? restaurant = restaurantDB.GetRestaurantByID(id);

            if (restaurant == null)
            {
                return NotFound();
            }

            // Migrated review display from Project 2 RestaurantPage.aspx.cs
            HttpClient client = httpClientFactory.CreateClient("ReviewApi");

            client.DefaultRequestHeaders.TryAddWithoutValidation(
                "Cookie", Request.Headers["Cookie"].ToString());

            try
            {
                string url = configuration["ReviewApiBaseUrl"]
                    + $"api/reviews/{id}";

                restaurant.Reviews = await client
                    .GetFromJsonAsync<List<Review>>(url)
                    ?? new List<Review>();
            }
            catch (HttpRequestException)
            {
                ViewData["ReviewError"] = "Unable to load reviews.";
            }

            return View(restaurant);

            ViewData["CanReply"] = false;

            if (User.IsInRole("Representative") &&
                int.TryParse(
                    User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                    out int representativeID))
            {
                ViewData["CanReply"] =
                    restaurantDB.GetRestaurantByRepresentative(representativeID) == id;
            }
        }
    }
}