using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;

namespace RestaurantFinderCore.Controllers
{
    [Authorize(Roles = "Reviewer")]
    public class ReviewController : Controller
    {
        private readonly RestaurantDB restaurantDB;
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IConfiguration configuration;

        public ReviewController(
            RestaurantDB restaurantDB,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            this.restaurantDB = restaurantDB;
            this.httpClientFactory = httpClientFactory;
            this.configuration = configuration;
        }

        [HttpGet]
        public IActionResult Create(int id)
        {
            var restaurant = restaurantDB.GetRestaurantByID(id);

            if (restaurant == null)
            {
                return NotFound();
            }

            ViewData["RestaurantName"] = restaurant.RestaurantName;

            ReviewForm model = new ReviewForm
            {
                RestaurantID = id,
                VisitDate = DateTime.Today
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReviewForm model)
        {
            var restaurant = restaurantDB.GetRestaurantByID(
                model.RestaurantID);

            if (restaurant == null)
            {
                return NotFound();
            }

            ViewData["RestaurantName"] = restaurant.RestaurantName;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.VisitDate > DateTime.Now)
            {
                ModelState.AddModelError(
                    "VisitDate", "Visit date cannot be in the future.");

                return View(model);
            }

            HttpClient client = httpClientFactory.CreateClient("ReviewApi");

            client.DefaultRequestHeaders.TryAddWithoutValidation(
                "Cookie", Request.Headers["Cookie"].ToString());

            client.DefaultRequestHeaders.TryAddWithoutValidation(
                "RequestVerificationToken",
                Request.Form["__RequestVerificationToken"].ToString());

            string url = configuration["ReviewApiBaseUrl"] + "api/reviews";

            try
            {
                var response = await client.PostAsJsonAsync(url, model);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(
                        "Details", "Restaurant",
                        new { id = model.RestaurantID });
                }
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError("", "Unable to connect to the Review API.");
                return View(model);
            }

            ModelState.AddModelError("", "Unable to submit review.");

            return View(model);
        }
    }
}