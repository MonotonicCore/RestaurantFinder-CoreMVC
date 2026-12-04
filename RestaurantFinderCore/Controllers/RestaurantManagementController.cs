using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;
using System.Security.Claims;

namespace RestaurantFinderCore.Controllers
{
    [Authorize(Roles = "Representative")]
    public class RestaurantManagementController : Controller
    {
        private readonly RestaurantDB restaurantDB;
        private readonly IWebHostEnvironment environment;

        public RestaurantManagementController(RestaurantDB restaurantDB, IWebHostEnvironment environment)
        {
            this.restaurantDB = restaurantDB;
            this.environment = environment;
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewData["Cuisines"] = restaurantDB.GetCuisines();

            return View("~/Views/Dashboard/RestaurantManagement/Create.cshtml", new RestaurantForm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RestaurantForm restaurant)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int representativeID))
            {
                return Forbid();
            }

            List<string> cuisines = restaurantDB.GetCuisines();

            ViewData["Cuisines"] = cuisines;

            if (!cuisines.Contains(restaurant.Cuisine))
            {
                ModelState.AddModelError("Cuisine", "Please select a valid cuisine.");
            }

            if (restaurant.Photos.Count > 5)
            {
                ModelState.AddModelError("Photos", "You can upload a maximum of 5 photos.");
            }

            foreach (IFormFile photo in restaurant.Photos)
            {
                if (photo.Length == 0 || photo.Length > 4 * 1024 * 1024 || !IsValidImage(photo))
                {
                    ModelState.AddModelError("Photos", "Each photo must be a valid JPG or PNG under 4 MB.");
                    break;
                }
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Dashboard/RestaurantManagement/Create.cshtml", restaurant);
            }

            try
            {
                string imageURL = await SaveRestaurantPhotos(restaurant.Photos);

                restaurantDB.AddRestaurant(restaurant, representativeID, imageURL);

                return RedirectToAction("Index", "Dashboard");
            }
            catch (SqlException)
            {
                ModelState.AddModelError("", "Unable to create restaurant.");
            }
            catch (IOException)
            {
                ModelState.AddModelError("Photos", "Unable to save restaurant photos.");
            }
            catch (UnauthorizedAccessException)
            {
                ModelState.AddModelError("Photos", "Unable to access the image folder.");
            }

            return View("~/Views/Dashboard/RestaurantManagement/Create.cshtml", restaurant);
        }

        private async Task<string> SaveRestaurantPhotos(List<IFormFile> photos)
        {
            if (photos.Count == 0)
            {
                return "";
            }

            string folderPath = Path.Combine(environment.WebRootPath, "Images");

            Directory.CreateDirectory(folderPath);

            string baseName = Guid.NewGuid().ToString("N");
            string imageURL = "";

            for (int i = 0; i < photos.Count; i++)
            {
                string extension = Path.GetExtension(photos[i].FileName).ToLowerInvariant();

                string fileName = baseName + (i == 0 ? "" : i.ToString()) + extension;

                string filePath = Path.Combine(folderPath, fileName);

                using (FileStream stream = new FileStream(filePath, FileMode.CreateNew))
                {
                    await photos[i].CopyToAsync(stream);
                }

                if (i == 0)
                {
                    imageURL = "~/Images/" + fileName;
                }
            }

            return imageURL;
        }

        private bool IsValidImage(IFormFile photo)
        {
            string extension = Path.GetExtension(photo.FileName).ToLowerInvariant();

            using Stream stream = photo.OpenReadStream();

            byte[] header = new byte[8];

            if (stream.ReadAtLeast(header, 8, false) < 8)
            {
                return false;
            }

            if (extension == ".jpg" || extension == ".jpeg")
            {
                return header[0] == 0xFF &&
                       header[1] == 0xD8 &&
                       header[2] == 0xFF;
            }

            if (extension == ".png")
            {
                return header.SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
            }

            return false;
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int representativeID))
            {
                return Forbid();
            }

            RestaurantForm? restaurant = restaurantDB.GetManagedRestaurant(id, representativeID);

            if (restaurant == null)
            {
                return NotFound();
            }

            ViewData["RestaurantID"] = id;
            ViewData["Cuisines"] = restaurantDB.GetCuisines();

            return View("~/Views/Dashboard/RestaurantManagement/Edit.cshtml", restaurant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RestaurantForm restaurant)
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int representativeID))
            {
                return Forbid();
            }

            RestaurantForm? existingRestaurant = restaurantDB.GetManagedRestaurant(id, representativeID);

            if (existingRestaurant == null)
            {
                return NotFound();
            }

            restaurant.ExistingImageURL = existingRestaurant.ExistingImageURL;

            List<string> cuisines = restaurantDB.GetCuisines();

            ViewData["RestaurantID"] = id;
            ViewData["Cuisines"] = cuisines;

            if (!cuisines.Contains(restaurant.Cuisine))
            {
                ModelState.AddModelError("Cuisine", "Please select a valid cuisine.");
            }

            if (restaurant.Photos.Count > 5)
            {
                ModelState.AddModelError("Photos", "You can upload a maximum of 5 photos.");
            }

            foreach (IFormFile photo in restaurant.Photos)
            {
                if (photo.Length == 0 || photo.Length > 4 * 1024 * 1024 || !IsValidImage(photo))
                {
                    ModelState.AddModelError("Photos", "Each photo must be a valid JPG or PNG under 4 MB.");
                    break;
                }
            }

            if (!ModelState.IsValid)
            {
                return View("~/Views/Dashboard/RestaurantManagement/Edit.cshtml", restaurant);
            }

            try
            {
                string? imageURL = null;

                if (restaurant.Photos.Count > 0)
                {
                    imageURL = await SaveRestaurantPhotos(restaurant.Photos);
                }

                bool updated = restaurantDB.UpdateRestaurant(restaurant, id, representativeID, imageURL);

                if (!updated)
                {
                    return NotFound();
                }

                return RedirectToAction("Index", "Dashboard");
            }
            catch (SqlException)
            {
                ModelState.AddModelError("", "Unable to update restaurant.");
            }
            catch (IOException)
            {
                ModelState.AddModelError("Photos", "Unable to save restaurant photos.");
            }
            catch (UnauthorizedAccessException)
            {
                ModelState.AddModelError("Photos", "Unable to access the image folder.");
            }

            return View("~/Views/Dashboard/RestaurantManagement/Edit.cshtml", restaurant);
        }

    }
}