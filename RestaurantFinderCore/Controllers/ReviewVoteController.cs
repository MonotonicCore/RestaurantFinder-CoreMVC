using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;
using System.Security.Claims;

namespace RestaurantFinderCore.Controllers
{
    [Authorize]
    public class ReviewVoteController : Controller
    {
        private readonly ReviewDB reviewDB;

        public ReviewVoteController(ReviewDB reviewDB)
        {
            this.reviewDB = reviewDB;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Vote(int reviewID, int voteValue)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int userID))
            {
                return Unauthorized();
            }

            if (reviewID <= 0 || (voteValue != 1 && voteValue != -1))
            {
                return BadRequest(new { message = "Invalid vote." });
            }

            try
            {
                ReviewVoteResult result = reviewDB.VoteReview(reviewID, userID, voteValue);

                return Json(result);
            }
            catch (SqlException ex) when (ex.Number == 50002)
            {
                return NotFound(new { message = "Review not found." });
            }
            catch (SqlException)
            {
                return StatusCode(500, new { message = "Unable to submit vote." });
            }
            catch (InvalidOperationException)
            {
                return StatusCode(500, new { message = "Unable to retrieve vote result." });
            }
        }
    }
}