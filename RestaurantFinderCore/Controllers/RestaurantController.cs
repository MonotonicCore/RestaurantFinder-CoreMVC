using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;
using System.Net.Http.Json;
using System.Security.Claims;

using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.Text.RegularExpressions;


namespace RestaurantFinderCore.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly RestaurantDB restaurantDB;
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IConfiguration configuration;
        private readonly IWebHostEnvironment environment;
        private readonly ReviewDB reviewDB;

        public RestaurantController(
            RestaurantDB restaurantDB,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IWebHostEnvironment environment,
            ReviewDB reviewDB)
        {
            this.restaurantDB = restaurantDB;
            this.httpClientFactory = httpClientFactory;
            this.configuration = configuration;
            this.environment = environment;
            this.reviewDB = reviewDB;
        }

        public async Task<IActionResult> Details(int id)
        {
            Restaurant? restaurant = restaurantDB.GetRestaurantByID(id);

            if (restaurant == null)
            {
                return NotFound();
            }

            restaurant.PhotoGallery = GetRestaurantPhotos(restaurant);

            //restaurant.PhotoGallery = restaurantDB.GetRestaurantPhotosByRestaurantID(id);

            HttpClient client = httpClientFactory.CreateClient("ReviewApi");

            client.DefaultRequestHeaders.TryAddWithoutValidation("Cookie", Request.Headers["Cookie"].ToString());

            Dictionary<int, int> userVotes = new Dictionary<int, int>();

            if (User.Identity?.IsAuthenticated == true)
            {
                if (int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int voterID))
                {
                    userVotes = reviewDB.GetUserVotes(id, voterID);
                }
            }

            ViewData["UserVotes"] = userVotes;

            try
            {
                string url = configuration["ReviewApiBaseUrl"] + $"api/reviews/{id}";

                restaurant.Reviews = await client .GetFromJsonAsync<List<Review>>(url) ?? new List<Review>();
            }
            catch (HttpRequestException)
            {
                ViewData["ReviewError"] = "Unable to load reviews.";
            }

            ViewData["CanReply"] = false;

            if (User.IsInRole("Representative"))
            {
                string? userID = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (int.TryParse(userID, out int representativeID))
                {
                    List<Restaurant> ownedRestaurants = restaurantDB.GetRestaurantsByRepresentative(representativeID);

                    foreach (Restaurant ownedRestaurant in ownedRestaurants)
                    {
                        if (ownedRestaurant.RestaurantID == id)
                        {
                            ViewData["CanReply"] = true;
                            break;
                        }
                    }
                }
            }

            return View(restaurant);
        }
        private List<RestaurantPhoto> GetRestaurantPhotos(Restaurant restaurant)
        {
            List<RestaurantPhoto> photos = new List<RestaurantPhoto>();

            if (string.IsNullOrWhiteSpace(restaurant.ImageURL))
            {
                return photos;
            }

            string fileName = Path.GetFileNameWithoutExtension(restaurant.ImageURL);
            string folderPath = Path.Combine(environment.WebRootPath, "Images");

            if (!Directory.Exists(folderPath))
            {
                return photos;
            }

            string[] files = Directory.GetFiles(folderPath);

            foreach (string file in files.OrderBy(file => file))
            {
                string name = Path.GetFileNameWithoutExtension(file);
                string extension = Path.GetExtension(file).ToLowerInvariant();

                if (extension != ".jpg" && extension != ".jpeg" &&
                    extension != ".png" && extension != ".webp")
                {
                    continue;
                }

                if (Regex.IsMatch(name, "^" + Regex.Escape(fileName) + "[0-9]*$", RegexOptions.IgnoreCase))
                {
                    RestaurantPhoto photo = new RestaurantPhoto();

                    photo.RestaurantID = restaurant.RestaurantID;
                    photo.ImageURL = "~/Images/" + Path.GetFileName(file);

                    photos.Add(photo);
                }
            }

            return photos;
        }

    }
}