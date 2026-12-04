namespace RestaurantFinderCore.Models
{
    public class RestaurantPhoto
    {
        public int PhotoID { get; set; }

        public int RestaurantID { get; set; }

        public string ImageURL { get; set; } = "";

        public string Caption { get; set; } = "";
    }
}