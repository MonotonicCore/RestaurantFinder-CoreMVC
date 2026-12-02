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

        //Migrated from Project 2 ReviewDB.GetReviews()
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
                review.ResponseText = row["ResponseText"].ToString() ?? "";

                review.ResponseDate = row["ResponseDate"] == DBNull.Value
                    ? null
                    : Convert.ToDateTime(row["ResponseDate"]);

                reviews.Add(review);
            }

            return reviews;
        }
        //Migrated from Project 2 ReviewDB.AddReview()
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
        //Migrated from Project 2 ReviewDB.GetUserReviews()
        public List<Review> GetUserReviews(int userID)
        {
            SqlCommand cmd = new SqlCommand("sp_ReviewGetByUser");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userID);

            DataSet ds = db.GetDataSet(cmd);

            List<Review> reviews = new List<Review>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                Review review = new Review();

                review.ReviewID = Convert.ToInt32(row["ReviewID"]);
                review.RestaurantName = row["RestaurantName"].ToString() ?? "";
                review.ReviewText = row["ReviewText"].ToString() ?? "";
                review.VisitDate = Convert.ToDateTime(row["VisitDate"]);

                review.OverallRating = Convert.ToInt32(row["OverallRating"]);
                review.FoodRating = Convert.ToInt32(row["FoodRating"]);
                review.ServiceRating = Convert.ToInt32(row["ServiceRating"]);
                review.AtmosphereRating = Convert.ToInt32(row["AtmosphereRating"]);
                review.PriceRating = Convert.ToInt32(row["PriceRating"]);

                reviews.Add(review);
            }

            return reviews;
        }

        //Migrated from Project 2 ReviewDB.GetReview()
        public EditReviewForm? GetReview(int reviewID, int userID)
        {
            SqlCommand cmd = new SqlCommand("sp_ReviewGetOne");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ReviewID", reviewID);
            cmd.Parameters.AddWithValue("@UserID", userID);

            DataSet ds = db.GetDataSet(cmd);

            if (ds.Tables[0].Rows.Count == 0)
                return null;

            DataRow row = ds.Tables[0].Rows[0];

            return new EditReviewForm
            {
                ReviewID = reviewID,
                VisitDate = Convert.ToDateTime(row["VisitDate"]),
                ReviewText = row["ReviewText"].ToString() ?? "",
                OverallRating = Convert.ToInt32(row["OverallRating"]),
                FoodRating = Convert.ToInt32(row["FoodRating"]),
                ServiceRating = Convert.ToInt32(row["ServiceRating"]),
                AtmosphereRating = Convert.ToInt32(row["AtmosphereRating"]),
                PriceRating = Convert.ToInt32(row["PriceRating"])
            };
        }

        //Migrated from Project 2 ReviewDB.UpdateReview()
        public int UpdateReview(Review review)
        {
            SqlCommand cmd = new SqlCommand("sp_ReviewUpdate");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ReviewID", review.ReviewID);
            cmd.Parameters.AddWithValue("@UserID", review.UserID);
            cmd.Parameters.AddWithValue("@VisitDate", review.VisitDate);
            cmd.Parameters.AddWithValue("@ReviewText", review.ReviewText);
            cmd.Parameters.AddWithValue("@OverallRating", review.OverallRating);
            cmd.Parameters.AddWithValue("@FoodRating", review.FoodRating);
            cmd.Parameters.AddWithValue("@ServiceRating", review.ServiceRating);
            cmd.Parameters.AddWithValue("@AtmosphereRating", review.AtmosphereRating);
            cmd.Parameters.AddWithValue("@PriceRating", review.PriceRating);

            return db.DoUpdate(cmd);
        }

        //Migrated from Project 2 ReviewDB.DeleteReview()
        public int DeleteReview(int reviewID, int userID)
        {
            SqlCommand cmd = new SqlCommand("sp_ReviewDelete");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ReviewID", reviewID);
            cmd.Parameters.AddWithValue("@UserID", userID);

            return db.DoUpdate(cmd);
        }
        //Migrated from Project 2 ReviewDB.AddResponse()
        public int AddResponse(int reviewID, int representativeID, string responseText)
        {
            SqlCommand cmd = new SqlCommand("sp_ReviewResponseAdd");

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ReviewID", reviewID);
            cmd.Parameters.AddWithValue("@RepresentativeID", representativeID);
            cmd.Parameters.AddWithValue("@ResponseText", responseText);

            return db.DoUpdate(cmd);
        }
    }
}