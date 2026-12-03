namespace RestaurantFinderCore.Models
{
    public class AccountSecurity
    {
        public int UserID { get; set; }

        public string Answer1Hash { get; set; } = "";
        public string Answer2Hash { get; set; } = "";
        public string Answer3Hash { get; set; } = "";

        public bool EmailVerified { get; set; }

        public Guid? ChallengeID { get; set; }

        public string? ChallengePurpose { get; set; }
        public string? VerificationCodeHash { get; set; }

        public DateTime? CodeExpiration { get; set; }

        public int? SelectedQuestion { get; set; }
        public int FailedAttempts { get; set; }
    }
}