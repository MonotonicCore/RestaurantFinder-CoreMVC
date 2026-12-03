using System.ComponentModel.DataAnnotations;

namespace RestaurantFinderCore.Models
{
    public class SuggestDiningRoomRestaurantRequest
    {
        [Range(1, int.MaxValue)]
        public int RestaurantID { get; set; }
    }
}