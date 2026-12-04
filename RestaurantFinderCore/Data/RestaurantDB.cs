using System;
using System.Data;
using Microsoft.Data.SqlClient;
using RestaurantFinderCore.Helpers;
using RestaurantFinderCore.Models;

namespace RestaurantFinderCore.Data
{
    public class RestaurantDB
    {
        private readonly DBConnect db;
        public RestaurantDB(DBConnect db)
        {
            this.db = db;
        }

        public List<RestaurantCardViewModel> SearchRestaurants(string city, string state, string cuisines)
        {
            using SqlCommand cmd = new SqlCommand("sp_RestaurantSearch");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@City", SqlDbType.NVarChar, 100).Value = city ?? "";
            cmd.Parameters.Add("@State", SqlDbType.NVarChar, 50).Value = state ?? "";
            cmd.Parameters.Add("@Cuisines", SqlDbType.NVarChar, 500).Value = cuisines ?? "";

            DataSet ds = db.GetDataSet(cmd);

            List<RestaurantCardViewModel> restaurants = new List<RestaurantCardViewModel>();

            if (ds.Tables.Count == 0)
            {
                return restaurants;
            }

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                RestaurantCardViewModel card = new RestaurantCardViewModel();

                card.Restaurant.RestaurantID = Convert.ToInt32(row["RestaurantID"]);
                card.Restaurant.RestaurantName = row["RestaurantName"].ToString() ?? "";
                card.Restaurant.City = row["City"].ToString() ?? "";
                card.Restaurant.State = row["State"].ToString() ?? "";
                card.Restaurant.Address = row["Address"].ToString() ?? "";
                card.Restaurant.ZipCode = row["ZipCode"].ToString() ?? "";
                card.Restaurant.Description = row["Description"].ToString() ?? "";
                card.Restaurant.Hours = row["Hours"].ToString() ?? "";
                card.Restaurant.Phone = row["Phone"].ToString() ?? "";
                card.Restaurant.ImageURL = row["ImageURL"].ToString() ?? "";

                card.CuisineNames = row["CuisineNames"].ToString() ?? "";
                card.ReviewCount = Convert.ToInt32(row["ReviewCount"]);

                card.OverallRating = row["OverallRating"] == DBNull.Value ? null : Convert.ToDecimal(row["OverallRating"]);
                card.FoodRating = row["FoodRating"] == DBNull.Value ? null : Convert.ToDecimal(row["FoodRating"]);
                card.ServiceRating = row["ServiceRating"] == DBNull.Value ? null : Convert.ToDecimal(row["ServiceRating"]);
                card.AtmosphereRating = row["AtmosphereRating"] == DBNull.Value ? null : Convert.ToDecimal(row["AtmosphereRating"]);
                card.PriceRating = row["PriceRating"] == DBNull.Value ? null : Convert.ToDecimal(row["PriceRating"]);

                restaurants.Add(card);
            }

            return restaurants;
        }
        public Restaurant? GetRestaurantByID(int id)
        {
            SqlCommand cmd = new SqlCommand("sp_GetRestaurantByID");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RestaurantID", id);

            DataSet ds = db.GetDataSet(cmd);

            if (ds.Tables[0].Rows.Count == 0)
            {
                return null;
            }

            DataRow row = ds.Tables[0].Rows[0];

            Restaurant restaurant = new Restaurant();

            restaurant.RestaurantID = Convert.ToInt32(row["RestaurantID"]);
            restaurant.RestaurantName = row["RestaurantName"].ToString() ?? "";
            restaurant.Address = row["Address"].ToString() ?? "";
            restaurant.City = row["City"].ToString() ?? "";
            restaurant.State = row["State"].ToString() ?? "";
            restaurant.ZipCode = row["ZipCode"].ToString() ?? "";
            restaurant.Description = row["Description"].ToString() ?? "";
            restaurant.Phone = row["Phone"].ToString() ?? "";
            restaurant.WebsiteURL = row["WebsiteURL"].ToString() ?? "";
            restaurant.Hours = row["Hours"].ToString() ?? "";
            restaurant.ImageURL = row["ImageURL"].ToString() ?? "";

            return restaurant;
        }
        //Migrated from Project 2 GetRestaurantByRepresentative()
        public int? GetRestaurantByRepresentative(int representativeID)
        {
            SqlCommand cmd = new SqlCommand("sp_RestaurantGetByRepresentative");

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RepresentativeID", representativeID);

            DataSet ds = db.GetDataSet(cmd);

            if (ds.Tables[0].Rows.Count == 0)
            {
                return null;
            }

            return Convert.ToInt32(ds.Tables[0].Rows[0]["RestaurantID"]);
        }
        public List<string> GetCuisines()
        {
            SqlCommand cmd = new SqlCommand("GetDiningRoomCuisines");
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = db.GetDataSet(cmd);

            List<string> cuisines = new List<string>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                cuisines.Add(row["CuisineName"].ToString() ?? "");
            }

            return cuisines;
        }

        public List<RestaurantPhoto> GetRestaurantPhotosByRestaurantID(int restaurantID)
        {
            SqlCommand cmd = new SqlCommand("sp_GetRestaurantPhotosByRestaurantID");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RestaurantID", restaurantID);

            DataSet ds = db.GetDataSet(cmd);

            List<RestaurantPhoto> photos = new List<RestaurantPhoto>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                RestaurantPhoto photo = new RestaurantPhoto();

                photo.PhotoID = Convert.ToInt32(row["PhotoID"]);
                photo.RestaurantID = Convert.ToInt32(row["RestaurantID"]);
                photo.ImageURL = row["ImageURL"].ToString() ?? "";
                photo.Caption = row["Caption"].ToString() ?? "";

                photos.Add(photo);
            }

            return photos;
        }

        public List<Restaurant> GetRestaurantsByRepresentative(int representativeID)
        {
            SqlCommand cmd = new SqlCommand("sp_GetRestaurantsByRepresentative");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RepresentativeID", representativeID);

            DataSet ds = db.GetDataSet(cmd);

            List<Restaurant> restaurants = new List<Restaurant>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                Restaurant restaurant = new Restaurant();

                restaurant.RestaurantID = Convert.ToInt32(row["RestaurantID"]);
                restaurant.RestaurantName = row["RestaurantName"].ToString() ?? "";
                restaurant.Address = row["Address"].ToString() ?? "";
                restaurant.City = row["City"].ToString() ?? "";
                restaurant.State = row["State"].ToString() ?? "";
                restaurant.ImageURL = row["ImageURL"].ToString() ?? "";
                restaurant.RepresentativeID = representativeID;

                restaurants.Add(restaurant);
            }

            return restaurants;
        }
        public int AddRestaurant(RestaurantForm restaurant, int representativeID, string imageURL = "")
        {
            SqlCommand cmd = new SqlCommand("sp_CreateManagedRestaurant");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RepresentativeID", representativeID);
            cmd.Parameters.AddWithValue("@RestaurantName", restaurant.RestaurantName);
            cmd.Parameters.AddWithValue("@Address", restaurant.Address);
            cmd.Parameters.AddWithValue("@City", restaurant.City);
            cmd.Parameters.AddWithValue("@State", restaurant.State.ToUpper());
            cmd.Parameters.AddWithValue("@ZipCode", restaurant.ZipCode);
            cmd.Parameters.AddWithValue("@Description", restaurant.Description);
            cmd.Parameters.AddWithValue("@Cuisine", restaurant.Cuisine);
            cmd.Parameters.AddWithValue("@Phone", restaurant.Phone ?? "");
            cmd.Parameters.AddWithValue("@OwnerName", restaurant.OwnerName ?? "");
            cmd.Parameters.AddWithValue("@WebsiteURL", restaurant.WebsiteURL ?? "");
            cmd.Parameters.AddWithValue("@SocialMediaURL", restaurant.SocialMediaURL ?? "");
            cmd.Parameters.AddWithValue("@Hours", restaurant.Hours ?? "");
            cmd.Parameters.AddWithValue("@ImageURL", imageURL);

            DataSet ds = db.GetDataSet(cmd);

            return Convert.ToInt32(ds.Tables[0].Rows[0]["RestaurantID"]);
        }

        public RestaurantForm? GetManagedRestaurant(int restaurantID, int representativeID)
        {
            SqlCommand cmd = new SqlCommand("sp_GetManagedRestaurant");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RestaurantID", restaurantID);
            cmd.Parameters.AddWithValue("@RepresentativeID", representativeID);

            DataSet ds = db.GetDataSet(cmd);

            if (ds.Tables[0].Rows.Count == 0)
            {
                return null;
            }

            DataRow row = ds.Tables[0].Rows[0];

            RestaurantForm restaurant = new RestaurantForm();

            restaurant.RestaurantName = row["RestaurantName"].ToString() ?? "";
            restaurant.Address = row["Address"].ToString() ?? "";
            restaurant.City = row["City"].ToString() ?? "";
            restaurant.State = row["State"].ToString() ?? "";
            restaurant.ZipCode = row["ZipCode"].ToString() ?? "";
            restaurant.Description = row["Description"].ToString() ?? "";
            restaurant.Cuisine = row["Cuisine"].ToString() ?? "";
            restaurant.Phone = row["Phone"].ToString() ?? "";
            restaurant.OwnerName = row["OwnerName"].ToString() ?? "";
            restaurant.WebsiteURL = row["WebsiteURL"].ToString() ?? "";
            restaurant.SocialMediaURL = row["SocialMediaURL"].ToString() ?? "";
            restaurant.Hours = row["Hours"].ToString() ?? "";
            restaurant.ExistingImageURL = row["ImageURL"].ToString() ?? "";

            return restaurant;
        }

        public bool UpdateRestaurant(RestaurantForm restaurant, int restaurantID, int representativeID, string? imageURL)
        {
            SqlCommand cmd = new SqlCommand("sp_UpdateManagedRestaurant");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RestaurantID", restaurantID);
            cmd.Parameters.AddWithValue("@RepresentativeID", representativeID);
            cmd.Parameters.AddWithValue("@RestaurantName", restaurant.RestaurantName);
            cmd.Parameters.AddWithValue("@Address", restaurant.Address);
            cmd.Parameters.AddWithValue("@City", restaurant.City);
            cmd.Parameters.AddWithValue("@State", restaurant.State.ToUpper());
            cmd.Parameters.AddWithValue("@ZipCode", restaurant.ZipCode);
            cmd.Parameters.AddWithValue("@Description", restaurant.Description);
            cmd.Parameters.AddWithValue("@Cuisine", restaurant.Cuisine);
            cmd.Parameters.AddWithValue("@Phone", restaurant.Phone ?? "");
            cmd.Parameters.AddWithValue("@OwnerName", restaurant.OwnerName ?? "");
            cmd.Parameters.AddWithValue("@WebsiteURL", restaurant.WebsiteURL ?? "");
            cmd.Parameters.AddWithValue("@SocialMediaURL", restaurant.SocialMediaURL ?? "");
            cmd.Parameters.AddWithValue("@Hours", restaurant.Hours ?? "");
            cmd.Parameters.AddWithValue("@ImageURL", (object?)imageURL ?? DBNull.Value);

            DataSet ds = db.GetDataSet(cmd);

            return Convert.ToBoolean(ds.Tables[0].Rows[0]["Updated"]);
        }

    }
}