namespace RestaurantFinderCore.Models
{
    public class DiningRoomMessage
    {
        public int MessageID { get; set; }
        public int RoomID { get; set; }
        public int UserID { get; set; }

        public string Username { get; set; } = "";
        public string Content { get; set; } = "";

        public DateTime SentAt { get; set; }

        public List<DiningRoomReaction> Reactions { get; set; } = new();
    }
}
