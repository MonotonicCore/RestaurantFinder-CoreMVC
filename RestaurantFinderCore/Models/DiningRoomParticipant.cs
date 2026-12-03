namespace RestaurantFinderCore.Models
{
    public class DiningRoomParticipant
    {
        public int UserID { get; set; }
        public string Username { get; set; } = "";

        public DateTime JoinedAt { get; set; }
        public bool IsHost { get; set; }
    }
}
