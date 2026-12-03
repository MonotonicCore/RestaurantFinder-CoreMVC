using System.ComponentModel.DataAnnotations;

namespace RestaurantFinderCore.Models
{
    public class RecoveryViewModel
    {
        public string Username { get; set; } = "";

        [EmailAddress]
        public string? Email { get; set; }
    }
}