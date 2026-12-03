namespace RestaurantFinderCore.Models
{
    public class DiningRoom
    {
        public int RoomID { get; set; }
        public int HostUserID { get; set; }
        public string HostUsername { get; set; } = "";

        public string RoomName { get; set; } = "";
        public string? RoomDescription { get; set; }
        public string DiningLocation { get; set; } = "";

        public int? CuisineID { get; set; }
        public string CuisineName { get; set; } = "Any Cuisine";
        public string Budget { get; set; } = "";

        public int MaxParticipants { get; set; }
        public int ParticipantCount { get; set; }

        public bool IsPublic { get; set; }
        public string RoomCode { get; set; } = "";

        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
