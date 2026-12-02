using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;
using System.Security.Claims;

namespace RestaurantFinderCore.Controllers
{
    [Authorize(Roles = "Reviewer")]
    public class MyReviewsController : Controller
    {
        private readonly ReviewDB reviewDB;
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IConfiguration configuration;

        public MyReviewsController(
            ReviewDB reviewDB,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            this.reviewDB = reviewDB;
            this.httpClientFactory = httpClientFactory;
            this.configuration = configuration;
        }

        //Migrated from Project 2 MyReviews.aspx
        public IActionResult Index()
        {
            if (!int.TryParse(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                out int userID))
            {
                return Unauthorized();
            }

            return View(reviewDB.GetUserReviews(userID));
        }

        //Migrated from Project 2 EditReview.aspx
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!int.TryParse(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                out int userID))
            {
                return Unauthorized();
            }

            var review = reviewDB.GetReview(id, userID);

            if (review == null)
                return NotFound();

            return View(review);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditReviewForm model)
        {
            if (!ModelState.IsValid)
                return View(model);

            HttpClient client = CreateApiClient();

            string url = configuration["ReviewApiBaseUrl"]
                + $"api/reviews/{model.ReviewID}";

            try
            {
                var response = await client.PutAsJsonAsync(url, model);

                if (response.IsSuccessStatusCode)
                    return RedirectToAction("Index");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError("", "Unable to connect to the Review API.");
                return View(model);
            }

            ModelState.AddModelError("", "Unable to update review.");

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            HttpClient client = CreateApiClient();

            string url = configuration["ReviewApiBaseUrl"]
                + $"api/reviews/{id}";

            try
            {
                var response = await client.DeleteAsync(url);

                if (!response.IsSuccessStatusCode)
                    TempData["ReviewError"] = "Unable to delete review.";
            }
            catch (HttpRequestException)
            {
                TempData["ReviewError"] = "Unable to connect to the Review API.";
            }

            return RedirectToAction("Index");
        }

        private HttpClient CreateApiClient()
        {
            HttpClient client = httpClientFactory.CreateClient("ReviewApi");

            client.DefaultRequestHeaders.TryAddWithoutValidation(
                "Cookie", Request.Headers["Cookie"].ToString());

            client.DefaultRequestHeaders.TryAddWithoutValidation(
                "RequestVerificationToken",
                Request.Form["__RequestVerificationToken"].ToString());

            return client;
        }
    }
}