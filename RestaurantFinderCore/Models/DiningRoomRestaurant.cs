namespace RestaurantFinderCore.Models
{
    public class DiningRoomRestaurant
    {
        public int RestaurantID { get; set; }

        public string RestaurantName { get; set; } = "";
        public string City { get; set; } = "";
        public string State { get; set; } = "";
        public string? ImageURL { get; set; }

        public int SuggestedBy { get; set; }
        public string SuggestedByUsername { get; set; } = "";
        public DateTime SuggestedAt { get; set; }

        public int Votes { get; set; }
        public bool IsVoted { get; set; }
    }
}
