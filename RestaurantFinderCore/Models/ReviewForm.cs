using System.ComponentModel.DataAnnotations;

namespace RestaurantFinderCore.Models
{
    public class ReviewInput
    {
        [Required]
        public DateTime? VisitDate { get; set; }

        [Required]
        [StringLength(2000)]
        public string ReviewText { get; set; } = "";

        [Range(1, 5)]
        public int OverallRating { get; set; } = 5;

        [Range(1, 5)]
        public int FoodRating { get; set; } = 5;

        [Range(1, 5)]
        public int ServiceRating { get; set; } = 5;

        [Range(1, 5)]
        public int AtmosphereRating { get; set; } = 5;

        [Range(1, 5)]
        public int PriceRating { get; set; } = 3;
    }

    public class ReviewForm : ReviewInput
    {
        [Range(1, int.MaxValue)]
        public int RestaurantID { get; set; }
    }

    public class EditReviewForm : ReviewInput
    {
        [Range(1, int.MaxValue)]
        public int ReviewID { get; set; }
    }
}