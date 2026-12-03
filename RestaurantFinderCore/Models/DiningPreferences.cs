namespace RestaurantFinderCore.Models
{
    public class DiningPreferences
    {
        public string DiningLocation { get; set; } = "";
        public int? CuisineID { get; set; }

        public string Budget { get; set; } = "Any";
        public int MaxParticipants { get; set; } = 10;

        public bool IsPublic { get; set; } = true;
    }
}