namespace RestaurantFinderCore.Models
{
    public class RecentDiningDiscussion
    {
        public int RoomID { get; set; }
        public string RoomName { get; set; } = "";
        public string DiningLocation { get; set; } = "";

        public int MessageCount { get; set; }
        public DateTime LastMessageAt { get; set; }
    }
}