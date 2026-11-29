using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;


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

        
        [HttpPost]
        [ValidateAntiForgeryToken]

        // post method , save by cookies, not session anymore compare to project 2
        // logout removes the auth cookie, while login keeps it
        //public IActionResult LoginPage(LoginViewModel model)
        public async Task<IActionResult> LoginPage(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            User? user = db.GetUserByUsername(model.Username.Trim());

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(model);
            }

            PasswordHasher<User> hasher = new PasswordHasher<User>();

            var result = hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(model);
            }

            // save user identity after successful login
            var claims = new List<Claim>
    {
            new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.UserType)
    };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity)
            );

            return RedirectToAction("MainPage", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("MainPage", "Home");
        }


    }
}
