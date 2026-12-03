using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;
using System.Security.Claims;

using RestaurantFinderCore.Services;

namespace RestaurantFinderCore.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/groupdining/rooms/{roomID:int}")]
    [AutoValidateAntiforgeryToken]
    public class GroupDiningApiController : ControllerBase
    {
        private readonly GroupDiningDB db;

        public GroupDiningApiController(GroupDiningDB db)
        {
            this.db = db;
        }

        [HttpGet("messages")]
        public ActionResult<List<DiningRoomMessage>> GetMessages(
            int roomID, int? beforeMessageID = null)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (roomID <= 0 || beforeMessageID <= 0)
            {
                return BadRequest("Invalid request");
            }

            try
            {
                if (db.GetDiningRoom(roomID, userID) == null)
                {
                    return NotFound("Room not found");
                }

                List<DiningRoomMessage> messages =
                    db.GetDiningRoomMessages(roomID, userID, beforeMessageID);

                return Ok(messages);
            }
            catch (SqlException)
            {
                return StatusCode(500, "Unable to retrieve messages");
            }
        }

        private int GetCurrentUserID()
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(userID, out int id) && id > 0)
            {
                return id;
            }

            return 0;
        }

        private ActionResult GetDatabaseError(SqlException ex)
        {
            return ex.Number switch
            {
                50001 => NotFound("Room does not exist or is inactive"),
                50002 => Conflict("Room is full"),
                50003 => StatusCode(403, "User is not a participant"),
                50004 => BadRequest("Message cannot be empty"),
                50005 => BadRequest("Invalid reaction type"),
                50006 => NotFound("Message not found"),
                50007 => NotFound("Restaurant not found"),
                50008 => BadRequest("Restaurant has not been suggested"),
                _ => StatusCode(500, "Unable to complete request")
            };
        }

        [HttpGet("reactions")]
        public ActionResult<List<DiningRoomReaction>> GetReactions(int roomID, int? beforeMessageID = null)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (roomID <= 0 || beforeMessageID is <= 0)
            {
                return BadRequest("Invalid request");
            }

            try
            {
                if (db.GetDiningRoom(roomID, userID) == null)
                {
                    return NotFound("Room not found");
                }

                return Ok(db.GetDiningRoomReactions(
                    roomID, userID, beforeMessageID
                ));
            }
            catch (SqlException ex)
            {
                return GetDatabaseError(ex);
            }
        }

        [HttpPut("reactions")]
        public async Task<ActionResult<DiningRoomReaction>> SetReaction(int roomID, [FromBody] SetDiningRoomReactionRequest request, [FromServices] AblyService ablyService)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (roomID <= 0 || request.MessageID <= 0 || !request.IsReacted.HasValue || request.ReactionType is not ("Like" or "Love" or "Favorite" or "Fire" or "Agree" or "Disagree"))
            {
                return BadRequest("Invalid reaction");
            }

            DiningRoomReaction reaction;

            try
            {
                reaction = db.SetDiningRoomReaction(roomID, request.MessageID, userID, request.ReactionType, request.IsReacted.Value);
            }
            catch (SqlException ex)
            {
                return GetDatabaseError(ex);
            }

            try
            {
                await ablyService.PublishReactionChanged(roomID, request.MessageID);
            }
            catch (Exception)
            {
                Response.Headers["X-Realtime-Status"] = "failed";
            }

            return Ok(reaction);
        }

        [HttpGet("restaurants")]
        public ActionResult<List<DiningRoomRestaurant>> GetRestaurants(int roomID)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (roomID <= 0)
            {
                return BadRequest("Invalid room");
            }

            try
            {
                if (db.GetDiningRoom(roomID, userID) == null)
                {
                    return NotFound("Room not found");
                }

                return Ok(db.GetDiningRoomRestaurants(roomID, userID));
            }
            catch (SqlException ex)
            {
                return GetDatabaseError(ex);
            }
        }

        //[HttpPost("restaurants")]
        //public ActionResult<List<DiningRoomRestaurant>> SuggestRestaurant(
        //    int roomID, [FromBody] SuggestDiningRoomRestaurantRequest request)
        //{
        //    int userID = GetCurrentUserID();

        //    if (userID == 0)
        //    {
        //        return Unauthorized();
        //    }

        //    if (roomID <= 0 || request.RestaurantID <= 0)
        //    {
        //        return BadRequest("Invalid restaurant");
        //    }

        //    try
        //    {
        //        db.SuggestDiningRoomRestaurant(
        //            roomID,
        //            request.RestaurantID,
        //            userID
        //        );

        //        return Ok(db.GetDiningRoomRestaurants(roomID, userID));
        //    }
        //    catch (SqlException ex)
        //    {
        //        return GetDatabaseError(ex);
        //    }
        //}

        [HttpPost("restaurants")]
        public async Task<ActionResult<List<DiningRoomRestaurant>>> SuggestRestaurant(int roomID, [FromBody] SuggestDiningRoomRestaurantRequest request, [FromServices] AblyService ablyService)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (roomID <= 0 || request.RestaurantID <= 0)
            {
                return BadRequest("Invalid restaurant");
            }

            try
            {
                db.SuggestDiningRoomRestaurant(roomID, request.RestaurantID, userID);
            }
            catch (SqlException ex)
            {
                return GetDatabaseError(ex);
            }

            try
            {
                await ablyService.PublishRestaurantsChanged(roomID);
            }
            catch (Exception)
            {
                Response.Headers["X-Realtime-Status"] = "failed";
            }

            return Ok(db.GetDiningRoomRestaurants(roomID, userID));
        }

        //[HttpPut("votes/{restaurantID:int}")]
        //public ActionResult<List<DiningRoomRestaurant>> SetVote(int roomID, int restaurantID)
        //{
        //    return UpdateVote(roomID, restaurantID, true);
        //}

        //[HttpDelete("votes/{restaurantID:int}")]
        //public ActionResult<List<DiningRoomRestaurant>> RemoveVote(int roomID, int restaurantID)
        //{
        //    return UpdateVote(roomID, restaurantID, false);
        //}

        //private ActionResult<List<DiningRoomRestaurant>> UpdateVote(int roomID, int restaurantID, bool isVoted)
        //{
        //    int userID = GetCurrentUserID();

        //    if (userID == 0)
        //    {
        //        return Unauthorized();
        //    }

        //    if (roomID <= 0 || restaurantID <= 0)
        //    {
        //        return BadRequest("Invalid request");
        //    }

        //    try
        //    {
        //        db.SetDiningRoomVote(
        //            roomID,
        //            restaurantID,
        //            userID,
        //            isVoted
        //        );

        //        return Ok(db.GetDiningRoomRestaurants(roomID, userID));
        //    }
        //    catch (SqlException ex)
        //    {
        //        return GetDatabaseError(ex);
        //    }
        //}

        [HttpPut("votes/{restaurantID:int}")]
        public async Task<ActionResult<List<DiningRoomRestaurant>>> SetVote(int roomID, int restaurantID, [FromServices] AblyService ablyService)
        {
            return await UpdateVote(roomID, restaurantID, true, ablyService);
        }

        [HttpDelete("votes/{restaurantID:int}")]
        public async Task<ActionResult<List<DiningRoomRestaurant>>> RemoveVote(int roomID, int restaurantID, [FromServices] AblyService ablyService)
        {
            return await UpdateVote(roomID, restaurantID, false, ablyService);
        }

        private async Task<ActionResult<List<DiningRoomRestaurant>>> UpdateVote(int roomID, int restaurantID, bool isVoted, AblyService ablyService)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (roomID <= 0 || restaurantID <= 0)
            {
                return BadRequest("Invalid request");
            }

            try
            {
                db.SetDiningRoomVote(roomID, restaurantID, userID, isVoted);
            }
            catch (SqlException ex)
            {
                return GetDatabaseError(ex);
            }

            try
            {
                await ablyService.PublishRestaurantsChanged(roomID);
            }
            catch (Exception)
            {
                Response.Headers["X-Realtime-Status"] = "failed";
            }

            return Ok(db.GetDiningRoomRestaurants(roomID, userID));
        }

        [HttpGet("token")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> GetAblyToken(int roomID, [FromServices] AblyService ablyService)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (roomID <= 0)
            {
                return BadRequest("Invalid room");
            }

            try
            {
                if (db.GetDiningRoom(roomID, userID) == null)
                {
                    return NotFound("Room not found");
                }

                string tokenRequest = await ablyService.CreateTokenRequest(
                    roomID,
                    userID
                );

                return Content(tokenRequest, "application/json");
            }
            catch (SqlException ex)
            {
                return GetDatabaseError(ex);
            }
            catch (Exception)
            {
                return StatusCode(503, "Unable to authorize realtime connection");
            }
        }

        [HttpPost("messages")]
        public async Task<ActionResult<DiningRoomMessage>> SendMessage(
            int roomID,
            [FromBody] SendDiningRoomMessageRequest request,
            [FromServices] AblyService ablyService)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (roomID <= 0 ||
                string.IsNullOrWhiteSpace(request.Content) ||
                request.Content.Length > 1000)
            {
                return BadRequest("Invalid message");
            }

            DiningRoomMessage message;

            try
            {
                message = db.SendDiningRoomMessage(
                    roomID,
                    userID,
                    request.Content.Trim()
                );
            }
            catch (SqlException ex)
            {
                return GetDatabaseError(ex);
            }

            message.SentAt = DateTime.SpecifyKind(
                message.SentAt, DateTimeKind.Utc
            );

            try
            {
                await ablyService.PublishMessage(message);
            }
            catch (Exception)
            {
                Response.Headers["X-Realtime-Status"] = "failed";
            }

            return StatusCode(201, message);
        }

        [HttpGet("participants")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public ActionResult<List<DiningRoomParticipant>> GetParticipants(int roomID)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (roomID <= 0)
            {
                return BadRequest("Invalid room");
            }

            try
            {
                if (db.GetDiningRoom(roomID, userID) == null)
                {
                    return NotFound("Room not found");
                }

                return Ok(db.GetDiningRoomParticipants(roomID, userID));
            }
            catch (SqlException ex)
            {
                return GetDatabaseError(ex);
            }
        }

        [HttpGet("restaurant-search")]
        public ActionResult<List<DiningRoomRestaurantOption>> SearchRestaurants(int roomID, string? search = null)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (roomID <= 0 || search?.Length > 100)
            {
                return BadRequest("Invalid request");
            }

            try
            {
                if (db.GetDiningRoom(roomID, userID) == null)
                {
                    return NotFound("Room not found");
                }

                return Ok(db.SearchDiningRoomRestaurants(search?.Trim() ?? ""));
            }
            catch (SqlException ex)
            {
                return GetDatabaseError(ex);
            }
        }

    }
}