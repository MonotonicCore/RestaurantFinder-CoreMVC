using System.ComponentModel.DataAnnotations;

namespace RestaurantFinderCore.Models
{
    public class RegisterViewModel
    {
        [Required]
        [StringLength(50)]
        public string Username { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = "";

        [Required]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string Answer1 { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string Answer2 { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string Answer3 { get; set; } = "";
       
        [Required]
        public string UserType { get; set; } = "Reviewer";
        public bool RememberUsername { get; set; }
    }
}