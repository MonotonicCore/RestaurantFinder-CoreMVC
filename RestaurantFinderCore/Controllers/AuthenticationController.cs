using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;


namespace RestaurantFinderCore.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly UserDB db;

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult LoginPage()
        {
            return View();
        }
        public IActionResult RegisterPage()
        {
            return View();
        }

        public AuthenticationController(UserDB db)
        {
            this.db = db;
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RegisterPage(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            model.Username = model.Username.Trim();

            if (db.GetUserByUsername(model.Username) != null)
            {
                ModelState.AddModelError("Username", "Username already exists.");
                return View(model);
            }

            User user = new User();
            user.Username = model.Username;
            user.Email = model.Email.Trim();
            user.UserType = "Reviewer";

            PasswordHasher<User> hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, model.Password);

            if (db.AddUser(user) <= 0)
            {
                ModelState.AddModelError("", "Registration failed.");
                return View(model);
            }

            return RedirectToAction("LoginPage");
        }

    }
}
