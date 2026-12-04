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

        public List<Review> GetReviews(int restaurantID)
        {
            using SqlCommand cmd = new SqlCommand("sp_ReviewGetByRestaurant");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RestaurantID", restaurantID);

            DataSet ds = db.GetDataSet(cmd);

            List<Review> reviews = new List<Review>();

            if (ds.Tables.Count == 0)
            {
                return reviews;
            }

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                Review review = new Review();

                review.ReviewID = Convert.ToInt32(row["ReviewID"]);
                review.RestaurantID = restaurantID;
                review.ReviewerName = row["ReviewerName"].ToString() ?? "";
                review.ReviewText = row["ReviewText"].ToString() ?? "";
                review.ReviewDate = Convert.ToDateTime(row["ReviewDate"]);

                if (row.Table.Columns.Contains("VisitDate") && row["VisitDate"] != DBNull.Value)
                {
                    review.VisitDate = Convert.ToDateTime(row["VisitDate"]);
                }

                ReadRatings(review, row);

                review.HelpfulCount = Convert.ToInt32(row["HelpfulCount"]);
                review.NotHelpfulCount = Convert.ToInt32(row["NotHelpfulCount"]);
                review.ResponseText = row["ResponseText"].ToString() ?? "";
                review.ResponseDate = row["ResponseDate"] == DBNull.Value ? null : Convert.ToDateTime(row["ResponseDate"]);

                reviews.Add(review);
            }

            return reviews;
        }

        public List<Review> GetUserReviews(int userID)
        {
            using SqlCommand cmd = new SqlCommand("sp_ReviewGetByUser");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userID);

            DataSet ds = db.GetDataSet(cmd);

            List<Review> reviews = new List<Review>();

            if (ds.Tables.Count == 0)
            {
                return reviews;
            }

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                Review review = new Review();

                review.ReviewID = Convert.ToInt32(row["ReviewID"]);
                review.RestaurantName = row["RestaurantName"].ToString() ?? "";
                review.ReviewText = row["ReviewText"].ToString() ?? "";

                if (row["VisitDate"] != DBNull.Value)
                {
                    review.VisitDate = Convert.ToDateTime(row["VisitDate"]);
                }

                ReadRatings(review, row);

                reviews.Add(review);
            }

            return reviews;
        }

        public EditReviewForm? GetReview(int reviewID, int userID)
        {
            using SqlCommand cmd = new SqlCommand("sp_ReviewGetOne");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ReviewID", reviewID);
            cmd.Parameters.AddWithValue("@UserID", userID);

            DataSet ds = db.GetDataSet(cmd);

            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                return null;
            }

            DataRow row = ds.Tables[0].Rows[0];

            EditReviewForm review = new EditReviewForm
            {
                ReviewID = reviewID,
                VisitDate = row["VisitDate"] == DBNull.Value ? null : Convert.ToDateTime(row["VisitDate"]),
                ReviewText = row["ReviewText"].ToString() ?? "",
                FoodRating = Convert.ToInt32(row["FoodRating"]),
                ServiceRating = Convert.ToInt32(row["ServiceRating"]),
                AtmosphereRating = ReadAtmosphereRating(row),
                PriceRating = Convert.ToInt32(row["PriceRating"])
            };

            return review;
        }

        public int AddReview(Review review)
        {
            using SqlCommand cmd = new SqlCommand("sp_ReviewAdd");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RestaurantID", review.RestaurantID);
            cmd.Parameters.AddWithValue("@UserID", review.UserID);
            cmd.Parameters.AddWithValue("@ReviewerName", review.ReviewerName);

            AddReviewParameters(cmd, review);

            DataSet ds = db.GetDataSet(cmd);

            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                throw new InvalidOperationException("The database did not return a review ID.");
            }

            return Convert.ToInt32(ds.Tables[0].Rows[0]["ReviewID"]);
        }

        public int UpdateReview(Review review)
        {
            using SqlCommand cmd = new SqlCommand("sp_ReviewUpdate");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ReviewID", review.ReviewID);
            cmd.Parameters.AddWithValue("@UserID", review.UserID);

            AddReviewParameters(cmd, review);

            return db.DoUpdate(cmd);
        }

        public int DeleteReview(int reviewID, int userID)
        {
            using SqlCommand cmd = new SqlCommand("sp_ReviewDelete");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ReviewID", reviewID);
            cmd.Parameters.AddWithValue("@UserID", userID);

            return db.DoUpdate(cmd);
        }

        public int AddResponse(int reviewID, int representativeID, string responseText)
        {
            using SqlCommand cmd = new SqlCommand("sp_ReviewResponseAdd");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ReviewID", reviewID);
            cmd.Parameters.AddWithValue("@RepresentativeID", representativeID);
            cmd.Parameters.AddWithValue("@ResponseText", responseText);

            return db.DoUpdate(cmd);
        }

        private static void ReadRatings(Review review, DataRow row)
        {
            review.OverallRating = Convert.ToDecimal(row["OverallRating"]);
            review.FoodRating = Convert.ToInt32(row["FoodRating"]);
            review.ServiceRating = Convert.ToInt32(row["ServiceRating"]);
            review.AtmosphereRating = ReadAtmosphereRating(row);
            review.PriceRating = Convert.ToInt32(row["PriceRating"]);
        }

        private static int ReadAtmosphereRating(DataRow row)
        {
            if (row["AtmosphereRating"] == DBNull.Value)
            {
                return 0;
            }

            return Convert.ToInt32(row["AtmosphereRating"]);
        }

        private static void AddReviewParameters(SqlCommand cmd, Review review)
        {
            cmd.Parameters.Add("@VisitDate", SqlDbType.DateTime).Value = review.VisitDate;
            cmd.Parameters.Add("@ReviewText", SqlDbType.NVarChar, 2000).Value = review.ReviewText;

            SqlParameter overallRating = cmd.Parameters.Add("@OverallRating", SqlDbType.Decimal);

            overallRating.Precision = 2;
            overallRating.Scale = 1;
            overallRating.Value = review.OverallRating;

            cmd.Parameters.Add("@FoodRating", SqlDbType.Int).Value = review.FoodRating;
            cmd.Parameters.Add("@ServiceRating", SqlDbType.Int).Value = review.ServiceRating;
            cmd.Parameters.Add("@AtmosphereRating", SqlDbType.Int).Value = review.AtmosphereRating;
            cmd.Parameters.Add("@PriceRating", SqlDbType.Int).Value = review.PriceRating;
        }

        public ReviewVoteResult VoteReview(int reviewID, int userID, int voteValue)
        {
            using SqlCommand cmd = new SqlCommand("sp_ReviewVote");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@ReviewID", SqlDbType.Int).Value = reviewID;
            cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
            cmd.Parameters.Add("@VoteValue", SqlDbType.Int).Value = voteValue;

            DataSet ds = db.GetDataSet(cmd);

            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                throw new InvalidOperationException("Unable to retrieve review vote result.");
            }

            DataRow row = ds.Tables[0].Rows[0];

            ReviewVoteResult result = new ReviewVoteResult();

            result.HelpfulCount = Convert.ToInt32(row["HelpfulCount"]);
            result.NotHelpfulCount = Convert.ToInt32(row["NotHelpfulCount"]);
            result.UserVote = Convert.ToInt32(row["UserVote"]);

            return result;
        }
        public Dictionary<int, int> GetUserVotes(int restaurantID, int userID)
        {
            using SqlCommand cmd = new SqlCommand("sp_ReviewGetUserVotes");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@RestaurantID", SqlDbType.Int).Value = restaurantID;
            cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

            DataSet ds = db.GetDataSet(cmd);

            Dictionary<int, int> votes = new Dictionary<int, int>();

            if (ds.Tables.Count == 0)
            {
                return votes;
            }

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                int reviewID = Convert.ToInt32(row["ReviewID"]);
                int voteValue = Convert.ToInt32(row["VoteValue"]);

                votes[reviewID] = voteValue;
            }

            return votes;
        }

    }
}