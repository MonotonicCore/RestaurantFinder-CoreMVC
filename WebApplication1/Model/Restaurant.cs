using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Model
{
    public class Restaurant
    {
        public int RestaurantID { get; set; }

        public int RepresentativeID { get; set; }

        public string RestaurantName { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string ZipCode { get; set; }

        public string Description { get; set; }

        public string Phone { get; set; }

        public string OwnerName { get; set; }

        public string WebsiteURL { get; set; }

        public string SocialMediaURL { get; set; }

        public string Hours { get; set; }
        public string ImageURL { get; set; }
    }
}