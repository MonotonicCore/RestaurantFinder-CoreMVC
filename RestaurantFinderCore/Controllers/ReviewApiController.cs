using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;
using System.Security.Claims;

namespace RestaurantFinderCore.Controllers
{
    [ApiController]
    [Route("api/reviews")]
    public class ReviewApiController : ControllerBase
    {
        private readonly ReviewDB reviewDB;
        private readonly RestaurantDB restaurantDB;

        public ReviewApiController(
            ReviewDB reviewDB,
            RestaurantDB restaurantDB)
        {
            this.reviewDB = reviewDB;
            this.restaurantDB = restaurantDB;
        }

        [HttpGet("{restaurantID}")]
        public IActionResult GetReviews(int restaurantID)
        {
            return Ok(reviewDB.GetReviews(restaurantID));
        }

        [HttpPost]
        [Authorize(Roles = "Reviewer")]
        [ValidateAntiForgeryToken]
        public IActionResult AddReview([FromBody] ReviewForm model)
        {
            if (restaurantDB.GetRestaurantByID(model.RestaurantID) == null)
            {
                return NotFound();
            }

            if (!int.TryParse(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                out int userID))
            {
                return Unauthorized();
            }

            if (model.VisitDate > DateTime.Now)
            {
                return BadRequest("Visit date cannot be in the future.");
            }

            Review review = new Review();

            review.RestaurantID = model.RestaurantID;
            review.UserID = userID;
            review.ReviewerName = User.Identity?.Name ?? "";
            review.VisitDate = model.VisitDate!.Value;
            review.ReviewText = model.ReviewText.Trim();

            review.OverallRating = model.OverallRating;
            review.FoodRating = model.FoodRating;
            review.ServiceRating = model.ServiceRating;
            review.AtmosphereRating = model.AtmosphereRating;
            review.PriceRating = model.PriceRating;

            int reviewID = reviewDB.AddReview(review);

            return Ok(new { ReviewID = reviewID });
        }
    }
}