using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;
using RestaurantFinderCore.Services;
using System.Security.Claims;

namespace RestaurantFinderCore.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly UserDB db;
        private readonly AccountSecurityDB securityDB;
        private readonly VerificationService verificationService;

        public AuthenticationController(
            UserDB db,
            AccountSecurityDB securityDB,
            VerificationService verificationService)
        {
            this.db = db;
            this.securityDB = securityDB;
            this.verificationService = verificationService;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult LoginPage()
        {
            string? username = Request.Cookies["SavedUsername"];

            return View(new LoginViewModel
            {
                Username = username ?? "",
                RememberUsername = !string.IsNullOrEmpty(username)
            });
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult RegisterPage()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterPage(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.UserType != "Reviewer" &&
                model.UserType != "Representative")
            {
                ModelState.AddModelError("UserType", "Invalid account type.");
                return View(model);
            }

            User user = new User
            {
                Username = model.Username.Trim(),
                Email = model.Email.Trim(),
                UserType = model.UserType
            };

            PasswordHasher<User> passwordHasher = new();

            user.PasswordHash = passwordHasher.HashPassword(
                user, model.Password);

            AccountSecurity security = new AccountSecurity();

            PasswordHasher<AccountSecurity> answerHasher = new();

            security.Answer1Hash = answerHasher.HashPassword(
                security, model.Answer1.Trim().ToLowerInvariant());

            security.Answer2Hash = answerHasher.HashPassword(
                security, model.Answer2.Trim().ToLowerInvariant());

            security.Answer3Hash = answerHasher.HashPassword(
                security, model.Answer3.Trim().ToLowerInvariant());

            user.UserID = securityDB.RegisterUser(user, security);

            if (user.UserID == 0)
            {
                ModelState.AddModelError("", "Username or email already exists.");
                return View(model);
            }

            SaveUsername(user.Username, model.RememberUsername);

            try
            {
                bool sent = await verificationService.SendVerification(
                    user, "VerifyEmail");

                TempData["VerificationMessage"] = sent
                    ? "Check your email for your verification code and link."
                    : "Please request another verification email.";
            }
            catch (System.Net.Mail.SmtpException)
            {
                TempData["VerificationMessage"] =
                    "Account created, but the verification email could not be sent.";
            }

            return RedirectToAction("LoginPage");
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginPage(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            User? user = db.GetUserByUsername(model.Username.Trim());

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(model);
            }

            PasswordHasher<User> hasher = new();

            var result = hasher.VerifyHashedPassword(
                user, user.PasswordHash, model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(model);
            }

            AccountSecurity? security = securityDB.GetSecurity(user.UserID);

            if (security != null && !security.EmailVerified)
            {
                ModelState.AddModelError("",
                    "Please verify your email before logging in.");

                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.UserType)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            SaveUsername(user.Username, model.RememberUsername);

            return RedirectToAction("MainPage", "Home");
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearSavedLogin()
        {
            SaveUsername("", false);

            return RedirectToAction("LoginPage");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("LoginPage");
        }

        private void SaveUsername(string username, bool remember)
        {
            string cookiePath = Request.PathBase.HasValue
                ? Request.PathBase.ToString()
                : "/";

            if (remember)
            {
                Response.Cookies.Append(
                    "SavedUsername",
                    username,
                    new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddDays(30),
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Lax,
                        Path = cookiePath
                    });
            }
            else
            {
                Response.Cookies.Delete(
                    "SavedUsername",
                    new CookieOptions { Path = cookiePath });
            }
        }
    }
}