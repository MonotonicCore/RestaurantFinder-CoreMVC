using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Services;

namespace RestaurantFinderCore.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly RestaurantDB restaurantDB;
        private readonly ChatService chatService;

        public ChatController(
            RestaurantDB restaurantDB, ChatService chatService)
        {
            this.restaurantDB = restaurantDB;
            this.chatService = chatService;
        }

        public IActionResult Index(int id)
        {
            var restaurant = restaurantDB.GetRestaurantByID(id);

            if (restaurant == null)
                return NotFound();

            return View(restaurant);
        }

        public async Task<IActionResult> Connect(int id)
        {
            if (!HttpContext.WebSockets.IsWebSocketRequest)
                return BadRequest();

            string expectedOrigin = $"{Request.Scheme}://{Request.Host}";

            if (Request.Headers["Origin"].ToString() != expectedOrigin)
                return BadRequest();

            var restaurant = restaurantDB.GetRestaurantByID(id);

            if (restaurant == null)
                return NotFound();

            using var socket =
                await HttpContext.WebSockets.AcceptWebSocketAsync();

            string username = User.Identity?.Name ?? "Unknown";

            await chatService.HandleConnection(socket, id, username);

            return new EmptyResult();
        }
    }
}