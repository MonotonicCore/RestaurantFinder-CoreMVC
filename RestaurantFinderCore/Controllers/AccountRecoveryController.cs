using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;
using RestaurantFinderCore.Services;
using System.Security.Cryptography;
using System.Net.Mail;

namespace RestaurantFinderCore.Controllers
{
    [AllowAnonymous]
    public class AccountRecoveryController : Controller
    {
        private readonly UserDB userDB;
        private readonly AccountSecurityDB securityDB;
        private readonly VerificationService verificationService;
        private readonly EmailService emailService;

        public AccountRecoveryController(
            UserDB userDB,
            AccountSecurityDB securityDB,
            VerificationService verificationService,
            EmailService emailService)
        {
            this.userDB = userDB;
            this.securityDB = securityDB;
            this.verificationService = verificationService;
            this.emailService = emailService;
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            ViewData["Mode"] = "ForgotPassword";

            return View("Request");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(
            RecoveryViewModel model)
        {
            User? user = userDB.GetUserByUsername(
                model.Username.Trim());

            if (user != null)
            {
                AccountSecurity? security =
                    securityDB.GetSecurity(user.UserID);

                if (security != null && security.EmailVerified)
                {
                    int question =
                        RandomNumberGenerator.GetInt32(1, 4);

                    try
                    {
                        await verificationService.SendVerification(
                            user, "ResetPassword", question);
                    }
                    catch (SmtpException)
                    {
                        // Allow the user to request another email later.
                    }
                }
            }

            TempData["VerificationMessage"] =
                "If the account exists and is eligible, a reset email has been sent.";

            return RedirectToAction("LoginPage", "Authentication");
        }

        [HttpGet]
        public IActionResult ResendVerification()
        {
            ViewData["Mode"] = "ResendVerification";

            return View("Request");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendVerification(
            RecoveryViewModel model)
        {
            User? user = userDB.GetUserByUsername(
                model.Username.Trim());

            if (user != null)
            {
                AccountSecurity? security =
                    securityDB.GetSecurity(user.UserID);

                if (security != null && !security.EmailVerified)
                {
                    try
                    {
                        await verificationService.SendVerification(
                            user, "VerifyEmail");
                    }
                    catch (SmtpException ex)
                    {
                        System.Diagnostics.Debug.WriteLine(ex.ToString());
                    }
                }
                }

            TempData["VerificationMessage"] =
                "If verification is required, an email will be sent.";

            return RedirectToAction("LoginPage", "Authentication");
        }

        [HttpGet]
        public IActionResult ForgotUsername()
        {
            ViewData["Mode"] = "ForgotUsername";

            return View("Request");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotUsername(
            RecoveryViewModel model)
        {
            if (ModelState.IsValid &&
                !string.IsNullOrWhiteSpace(model.Email))
            {
                string email = model.Email.Trim();

                List<string> usernames =
                    securityDB.GetUsernamesByEmail(email);

                if (usernames.Count > 0)
                {
                    try
                    {
                        await emailService.SendEmail(
                            email,
                            "RestaurantFinder Username Recovery",
                            "Your username(s): " +
                            string.Join(", ", usernames));
                    }
                    catch (SmtpException)
                    {
                        // Allow the user to request another email later.
                    }
                }
            }

            TempData["VerificationMessage"] =
                "If an account matches that email, your username will be sent.";

            return RedirectToAction("LoginPage", "Authentication");
        }

        [HttpGet]
        public IActionResult Verify(Guid id)
        {
            AccountSecurity? security =
                securityDB.GetChallenge(id);

            if (security == null)
            {
                TempData["VerificationMessage"] =
                    "The verification link is expired or invalid.";

                return RedirectToAction(
                    "LoginPage", "Authentication");
            }

            SetQuestion(security);

            VerifyViewModel model = new VerifyViewModel();

            model.ChallengeID = id;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Verify(VerifyViewModel model)
        {
            AccountSecurity? security =
                securityDB.GetChallenge(model.ChallengeID);

            if (security == null)
            {
                TempData["VerificationMessage"] =
                    "The verification link is expired or invalid.";

                return RedirectToAction(
                    "LoginPage", "Authentication");
            }

            SetQuestion(security);

            if (security.ChallengePurpose == "ResetPassword")
            {
                if (string.IsNullOrWhiteSpace(model.Answer))
                {
                    ModelState.AddModelError(
                        "Answer", "Enter your security answer.");
                }

                if (string.IsNullOrEmpty(model.Password) ||
                    model.Password.Length < 8)
                {
                    ModelState.AddModelError(
                        "Password", "Use at least 8 characters.");
                }

                if (model.Password != model.ConfirmPassword)
                {
                    ModelState.AddModelError(
                        "ConfirmPassword", "Passwords do not match.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            security = securityDB.TryChallenge(
                model.ChallengeID,
                security.ChallengePurpose!);

            if (security == null)
            {
                TempData["VerificationMessage"] =
                    "The code expired or has too many attempts.";

                return RedirectToAction(
                    "LoginPage", "Authentication");
            }

            PasswordHasher<AccountSecurity> hasher =
                new PasswordHasher<AccountSecurity>();

            var codeResult = hasher.VerifyHashedPassword(
                security,
                security.VerificationCodeHash!,
                model.Code);

            if (codeResult == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    "", "Incorrect verification code.");

                return View(model);
            }

            string? passwordHash = null;

            if (security.ChallengePurpose == "ResetPassword")
            {
                string answerHash = "";

                if (security.SelectedQuestion == 1)
                {
                    answerHash = security.Answer1Hash;
                }
                else if (security.SelectedQuestion == 2)
                {
                    answerHash = security.Answer2Hash;
                }
                else if (security.SelectedQuestion == 3)
                {
                    answerHash = security.Answer3Hash;
                }
                else
                {
                    return BadRequest("Invalid security question.");
                }

                var answerResult = hasher.VerifyHashedPassword(
                    security,
                    answerHash,
                    model.Answer!.Trim().ToLowerInvariant());

                if (answerResult == PasswordVerificationResult.Failed)
                {
                    ModelState.AddModelError(
                        "", "Incorrect security answer.");

                    return View(model);
                }

                PasswordHasher<User> passwordHasher =
                    new PasswordHasher<User>();

                passwordHash = passwordHasher.HashPassword(
                    new User(), model.Password!);
            }

            bool completed = securityDB.CompleteChallenge(
                model.ChallengeID,
                security.ChallengePurpose!,
                passwordHash);

            if (!completed)
            {
                ModelState.AddModelError(
                    "", "Unable to complete verification.");

                return View(model);
            }

            if (security.ChallengePurpose == "VerifyEmail")
            {
                TempData["VerificationMessage"] =
                    "Email verified successfully! You can now log in.";
            }
            else
            {
                TempData["VerificationMessage"] =
                    "Password reset successfully! You can now log in.";
            }

            return RedirectToAction(
                "LoginPage", "Authentication");
        }

        private void SetQuestion(AccountSecurity security)
        {
            ViewData["Purpose"] = security.ChallengePurpose;

            if (security.SelectedQuestion == 1)
            {
                ViewData["Question"] =
                    "What was your first pet's name?";
            }
            else if (security.SelectedQuestion == 2)
            {
                ViewData["Question"] =
                    "What city were you born in?";
            }
            else if (security.SelectedQuestion == 3)
            {
                ViewData["Question"] =
                    "What was your first school's name?";
            }
        }
    }
}