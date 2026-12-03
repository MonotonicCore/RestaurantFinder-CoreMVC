namespace RestaurantFinderCore.Models
{
    public class RoomViewModel
    {
        public DiningRoom Room { get; set; } = new();

        public int CurrentUserID { get; set; }

        public List<DiningRoomParticipant> Participants { get; set; } = new();
        public List<DiningRoomMessage> Messages { get; set; } = new();
        public List<DiningRoomRestaurant> Restaurants { get; set; } = new();
    }
}
