using System.ComponentModel.DataAnnotations;

namespace RestaurantFinderCore.Models
{
    public class VerifyViewModel
    {
        public Guid ChallengeID { get; set; }

        [Required]
        [StringLength(6, MinimumLength = 6)]
        public string Code { get; set; } = "";

        public string? Answer { get; set; }

        public string? Password { get; set; }

        public string? ConfirmPassword { get; set; }
    }
}