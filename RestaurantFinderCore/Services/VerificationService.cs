using Microsoft.AspNetCore.Identity;
using RestaurantFinderCore.Data;
using RestaurantFinderCore.Models;
using System.Security.Cryptography;

namespace RestaurantFinderCore.Services
{
    public class VerificationService
    {
        private readonly AccountSecurityDB securityDB;
        private readonly EmailService emailService;
        private readonly IConfiguration configuration;

        public VerificationService(
            AccountSecurityDB securityDB,
            EmailService emailService,
            IConfiguration configuration)
        {
            this.securityDB = securityDB;
            this.emailService = emailService;
            this.configuration = configuration;
        }

        public async Task<bool> SendVerification(
            User user, string purpose, int? question = null)
        {
            Guid challengeID = Guid.NewGuid();

            string code = RandomNumberGenerator
                .GetInt32(100000, 1000000).ToString();

            PasswordHasher<AccountSecurity> hasher = new();

            string codeHash = hasher.HashPassword(
                new AccountSecurity(), code);

            if (!securityDB.BeginChallenge(
                user.UserID, challengeID, purpose, codeHash, question))
            {
                return false;
            }

            string link = configuration["ReviewApiBaseUrl"]
                + $"AccountRecovery/Verify?id={challengeID}";

            string subject = "RestaurantFinder Verification";

            string body =
                $"Your verification code is: {code}\n\n" +
                $"Continue here: {link}\n\n" +
                "This code expires in 10 minutes.";

            await emailService.SendEmail(user.Email, subject, body);

            return true;
        }
    }
}