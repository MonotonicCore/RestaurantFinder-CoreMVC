using System.Data;
using Microsoft.Data.SqlClient;
using RestaurantFinderCore.Helpers;
using RestaurantFinderCore.Models;

namespace RestaurantFinderCore.Data
{
    public class ReviewDB
    {
        private readonly DBConnect db;

        public ReviewDB(DBConnect db)
        {
            this.db = db;
        }

        // Migrated from Project 2 ReviewDB.GetReviews()
        public List<Review> GetReviews(int restaurantID)
        {
            SqlCommand cmd = new SqlCommand(
                "sp_ReviewGetByRestaurant");

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@RestaurantID", restaurantID);

            DataSet ds = db.GetDataSet(cmd);

            List<Review> reviews = new List<Review>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                Review review = new Review();

                review.ReviewID = Convert.ToInt32(row["ReviewID"]);
                review.RestaurantID = restaurantID;
                review.ReviewerName = row["ReviewerName"].ToString() ?? "";
                review.ReviewText = row["ReviewText"].ToString() ?? "";
                review.ReviewDate = Convert.ToDateTime(row["ReviewDate"]);

                review.OverallRating = Convert.ToInt32(row["OverallRating"]);
                review.FoodRating = Convert.ToInt32(row["FoodRating"]);
                review.ServiceRating = Convert.ToInt32(row["ServiceRating"]);
                review.PriceRating = Convert.ToInt32(row["PriceRating"]);

                review.HelpfulCount = Convert.ToInt32(row["HelpfulCount"]);
                review.NotHelpfulCount = Convert.ToInt32(row["NotHelpfulCount"]);

                reviews.Add(review);
            }

            return reviews;
        }
        // Migrated from Project 2 ReviewDB.AddReview()
        public int AddReview(Review review)
        {
            SqlCommand cmd = new SqlCommand("sp_ReviewAdd");

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RestaurantID", review.RestaurantID);
            cmd.Parameters.AddWithValue("@UserID", review.UserID);
            cmd.Parameters.AddWithValue("@ReviewerName", review.ReviewerName);
            cmd.Parameters.AddWithValue("@VisitDate", review.VisitDate);
            cmd.Parameters.AddWithValue("@ReviewText", review.ReviewText);
            cmd.Parameters.AddWithValue("@OverallRating", review.OverallRating);
            cmd.Parameters.AddWithValue("@FoodRating", review.FoodRating);
            cmd.Parameters.AddWithValue("@ServiceRating", review.ServiceRating);
            cmd.Parameters.AddWithValue("@AtmosphereRating", review.AtmosphereRating);
            cmd.Parameters.AddWithValue("@PriceRating", review.PriceRating);

            DataSet ds = db.GetDataSet(cmd);

            return Convert.ToInt32(ds.Tables[0].Rows[0]["ReviewID"]);
        }
    }
}