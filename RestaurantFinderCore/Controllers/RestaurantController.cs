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

        public RestaurantController(
            RestaurantDB restaurantDB,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            this.restaurantDB = restaurantDB;
            this.httpClientFactory = httpClientFactory;
            this.configuration = configuration;
            this.environment = environment;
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

            try
            {
                string url = configuration["ReviewApiBaseUrl"] + $"api/reviews/{id}";

                restaurant.Reviews = await client .GetFromJsonAsync<List<Review>>(url) ?? new List<Review>();
            }
            catch (HttpRequestException)
            {
                ViewData["ReviewError"] = "Unable to load reviews.";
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