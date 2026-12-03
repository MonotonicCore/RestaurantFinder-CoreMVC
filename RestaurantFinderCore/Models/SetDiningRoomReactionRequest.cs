using System.ComponentModel.DataAnnotations;

namespace RestaurantFinderCore.Models
{
    public class SetDiningRoomReactionRequest
    {
        [Range(1, int.MaxValue)]
        public int MessageID { get; set; }

        [Required]
        [StringLength(20)]
        public string ReactionType { get; set; } = "";

        [Required]
        public bool? IsReacted { get; set; }
    }
}