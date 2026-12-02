using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Data;
using System.Security.Claims;

namespace RestaurantFinderCore.Controllers
{
    [Authorize(Roles = "Representative")]
    public class ReviewResponseController : Controller
    {
        private readonly RestaurantDB restaurantDB;
        private readonly ReviewDB reviewDB;

        public ReviewResponseController(
            RestaurantDB restaurantDB,
            ReviewDB reviewDB)
        {
            this.restaurantDB = restaurantDB;
            this.reviewDB = reviewDB;
        }

        //Migrated from Project 2 ManageRestaurantReviews.aspx.cs
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reply(
            int restaurantID,
            int reviewID,
            string responseText)
        {
            if (!int.TryParse(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                out int representativeID))
            {
                return Unauthorized();
            }

            int? ownedRestaurant =
                restaurantDB.GetRestaurantByRepresentative(representativeID);

            if (ownedRestaurant != restaurantID)
                return Forbid();

            var review = reviewDB.GetReviews(restaurantID)
                .Find(r => r.ReviewID == reviewID);

            if (review == null)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(review.ResponseText))
            {
                TempData["ResponseError"] = "This review already has a response.";
            }
            else if (string.IsNullOrWhiteSpace(responseText) ||
                     responseText.Length > 2000)
            {
                TempData["ResponseError"] = "Please enter a valid response.";
            }
            else
            {
                int result = reviewDB.AddResponse(
                    reviewID,
                    representativeID,
                    responseText.Trim());

                if (result <= 0)
                    TempData["ResponseError"] = "Unable to submit response.";
            }

            return RedirectToAction(
                "Details",
                "Restaurant",
                new { id = restaurantID });
        }
    }
}