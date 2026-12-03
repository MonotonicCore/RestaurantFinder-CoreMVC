using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Services;
using System.Security.Claims;

namespace RestaurantFinderCore.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/community")]
    public class CommunityApiController : ControllerBase
    {
        [HttpGet("token")]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> GetToken([FromServices] AblyService ablyService)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userID, out int id) || id <= 0)
            {
                return Unauthorized();
            }

            try
            {
                string tokenRequest = await ablyService.CreateCommunityTokenRequest(id);

                return Content(tokenRequest, "application/json");
            }
            catch (Exception)
            {
                return StatusCode(503, "Unable to authorize community connection");
            }
        }
    }
}