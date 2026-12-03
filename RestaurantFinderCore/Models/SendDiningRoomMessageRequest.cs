using System.ComponentModel.DataAnnotations;

namespace RestaurantFinderCore.Models
{
    public class SendDiningRoomMessageRequest
    {
        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = "";
    }
}