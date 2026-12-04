namespace RestaurantFinderCore.Models
{
    public class RestaurantCardViewModel
    {
        public Restaurant Restaurant { get; set; } = new Restaurant();

        public decimal? OverallRating { get; set; }
        public decimal? FoodRating { get; set; }
        public decimal? ServiceRating { get; set; }
        public decimal? PriceRating { get; set; }
        public decimal? AtmosphereRating { get; set; }
        public string CuisineNames { get; set; } = "";
        public int ReviewCount { get; set; }
    }
}
