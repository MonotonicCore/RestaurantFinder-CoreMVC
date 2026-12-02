namespace RestaurantFinderCore.Models
{
    public class ChatMessage
    {
        public int RestaurantID { get; set; }
        public string Username { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime Timestamp { get; set; }
    }
}