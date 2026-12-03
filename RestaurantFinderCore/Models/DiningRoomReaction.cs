namespace RestaurantFinderCore.Models
{
    public class DiningRoomReaction
    {
        public int MessageID { get; set; }

        public string ReactionType { get; set; } = "";
        public int ReactionCount { get; set; }

        public bool IsReacted { get; set; }
    }
}
