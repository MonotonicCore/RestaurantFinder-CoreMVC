using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;


namespace RestaurantFinderCore.Controllers
{
    [Authorize]
    public class GroupDiningController : Controller
    {
        private readonly GroupDiningDB db;

        public GroupDiningController(GroupDiningDB db)
        {
            this.db = db;
        }

        [HttpGet]
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.PublicRoomCount = db.GetPublicDiningRoomCount();
            ViewBag.ActiveDiscussionCount = db.GetActiveDiningDiscussionCount();
            ViewBag.RecentDiscussions = db.GetRecentDiningDiscussions();

            return View(db.GetPublicDiningRooms());
        }

        [HttpGet]
        public IActionResult CreateRoomPage()
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            DiningPreferences preferences = new DiningPreferences();

            try
            {
                preferences = db.GetDiningPreferences(userID);
            }
            catch (SqlException)
            {
                TempData["ErrorMessage"] = "Unable to retrieve saved preferences";
            }
            catch (JsonException)
            {
                TempData["ErrorMessage"] = "Unable to restore saved preferences";
            }

            ViewBag.DiningPreferences = preferences;

            return CreateRoomForm(preferences.CuisineID);
        }

        [HttpGet]
        public IActionResult JoinCodePage()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateRoomPage(string? roomName, string? roomDescription, string? diningLocation, int? cuisineID, string? budget, int maxParticipants, string? visibility)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (!ModelState.IsValid ||
                string.IsNullOrWhiteSpace(roomName) ||
                string.IsNullOrWhiteSpace(diningLocation) ||
                string.IsNullOrWhiteSpace(budget) ||
                roomName.Length > 100 ||
                roomDescription?.Length > 500 ||
                diningLocation.Length > 150 ||
                budget.Length > 20 ||
                maxParticipants < 2 ||
                maxParticipants > 50 ||
                (visibility != "Public" && visibility != "Private"))
            {
                TempData["ErrorMessage"] = "Please enter valid room information";

                return CreateRoomForm(cuisineID);
            }

            DiningRoom room = new DiningRoom
            {
                HostUserID = userID,

                RoomName = roomName.Trim(),
                RoomDescription = roomDescription?.Trim(),
                DiningLocation = diningLocation.Trim(),

                CuisineID = cuisineID,
                Budget = budget.Trim(),
                MaxParticipants = maxParticipants,

                IsPublic = visibility == "Public"
            };

            DiningPreferences preferences = new DiningPreferences
            {
                DiningLocation = room.DiningLocation,
                CuisineID = room.CuisineID,

                Budget = room.Budget,
                MaxParticipants = room.MaxParticipants,

                IsPublic = room.IsPublic
            };

            ViewBag.DiningPreferences = preferences;

            for (int i = 0; i < 5; i++)
            {
                room.RoomCode = GenerateRoomCode();

                try
                {
                    int roomID = db.CreateDiningRoom(room);

                    try
                    {
                        db.SaveDiningPreferences(userID, preferences);
                    }
                    catch (SqlException)
                    {
                        TempData["ErrorMessage"] = "Room created but unable to save preferences";
                    }

                    return RedirectToAction("RoomPage", new { roomID });
                }
                catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                {
                    continue;
                }
                catch (SqlException)
                {
                    TempData["ErrorMessage"] = "Unable to create room";

                    return CreateRoomForm(cuisineID);
                }
            }

            TempData["ErrorMessage"] = "Unable to generate a unique room code";

            return CreateRoomForm(cuisineID);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult JoinCodePage(string? roomCode)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(roomCode) || roomCode.Trim().Length != 6)
            {
                TempData["ErrorMessage"] = "Please enter a valid room code";

                return View();
            }

            try
            {
                roomCode = roomCode.Trim().ToUpperInvariant();

                int roomID = db.JoinDiningRoom(roomCode, userID);

                return RedirectToAction("RoomPage", new { roomID });
            }
            catch (SqlException ex)
            {
                TempData["ErrorMessage"] = GetJoinError(ex);

                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult JoinPublicRoom(int roomID)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (roomID <= 0)
            {
                return BadRequest();
            }

            try
            {
                db.JoinPublicDiningRoom(roomID, userID);

                return RedirectToAction("RoomPage", new { roomID });
            }
            catch (SqlException ex)
            {
                TempData["ErrorMessage"] = GetJoinError(ex);

                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult RoomPage(int roomID)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (roomID <= 0)
            {
                return NotFound();
            }

            DiningRoom? room = db.GetDiningRoom(roomID, userID);

            if (room == null)
            {
                return NotFound();
            }

            RoomViewModel model = new RoomViewModel
            {
                Room = room,
                CurrentUserID = userID,

                Participants = db.GetDiningRoomParticipants(roomID, userID),
                Messages = db.GetDiningRoomMessages(roomID, userID),
                Restaurants = db.GetDiningRoomRestaurants(roomID, userID)
            };

            List<DiningRoomReaction> reactions = db.GetDiningRoomReactions(roomID, userID);

            foreach (var message in model.Messages)
            {
                foreach (var reaction in reactions)
                {
                    if (message.MessageID == reaction.MessageID)
                    {
                        message.Reactions.Add(reaction);
                    }
                }
            }

            model.Room.ParticipantCount = model.Participants.Count;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LeaveRoom(int roomID)
        {
            int userID = GetCurrentUserID();

            if (userID == 0)
            {
                return Unauthorized();
            }

            if (roomID <= 0)
            {
                return BadRequest();
            }

            try
            {
                db.LeaveDiningRoom(roomID, userID);

                return RedirectToAction("Index");
            }
            catch (SqlException)
            {
                TempData["ErrorMessage"] = "Unable to leave room";

                return RedirectToAction("RoomPage", new { roomID });
            }
        }

        private IActionResult CreateRoomForm(int? cuisineID = null)
        {
            ViewBag.Cuisines = new SelectList(
                db.GetDiningRoomCuisines(),
                "Key",
                "Value",
                cuisineID
            );

            return View("CreateRoomPage");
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

        private string GenerateRoomCode()
        {
            const string characters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

            char[] code = new char[6];

            for (int i = 0; i < code.Length; i++)
            {
                code[i] = characters[RandomNumberGenerator.GetInt32(characters.Length)];
            }

            return new string(code);
        }

        private string GetJoinError(SqlException ex)
        {
            return ex.Number switch
            {
                50001 => "Room does not exist or is inactive",
                50002 => "Room is full",
                _ => "Unable to join room"
            };
        }

        [HttpGet]
        public IActionResult LoadPublicRooms(int offset = 0)
        {
            if (offset < 0)
            {
                return BadRequest();
            }

            List<DiningRoom> rooms = db.GetPublicDiningRooms(offset);

            return PartialView("_PublicRoomCards", rooms);
        }


    }
}