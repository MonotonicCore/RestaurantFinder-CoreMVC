using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace RestaurantFinderCore.Models
{
    public class RestaurantForm
    {
        [Required]
        [StringLength(100)]
        public string RestaurantName { get; set; } = "";

        [Required]
        [StringLength(150)]
        public string Address { get; set; } = "";

        [Required]
        [StringLength(75)]
        public string City { get; set; } = "";

        [Required]
        [RegularExpression(@"^[A-Za-z]{2}$")]
        public string State { get; set; } = "";

        [Required]
        [StringLength(10)]
        public string ZipCode { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";

        [Required]
        public string Cuisine { get; set; } = "";

        [StringLength(20)]
        public string? Phone { get; set; }

        public string? OwnerName { get; set; }

        [Url]
        public string? WebsiteURL { get; set; }

        [Url]
        public string? SocialMediaURL { get; set; }

        public string? Hours { get; set; }
        public List<IFormFile> Photos { get; set; } = new List<IFormFile>();

        [BindNever]
        public string? ExistingImageURL { get; set; }

    }
}