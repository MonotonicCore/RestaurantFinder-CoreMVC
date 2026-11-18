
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

        // testing, adding the other fields after
        public List<Restaurant> SearchRestaurants(string city, string state, string cuisines)
        {
            SqlCommand cmd = new SqlCommand("sp_RestaurantSearch");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@City", city);
            cmd.Parameters.AddWithValue("@State", state);
            cmd.Parameters.AddWithValue("@Cuisines", cuisines);

            DataSet ds = db.GetDataSet(cmd);

            List<Restaurant> restaurants = new List<Restaurant>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                Restaurant restaurant = new Restaurant();

                restaurant.RestaurantID = Convert.ToInt32(row["RestaurantID"]);
                restaurant.RestaurantName = row["RestaurantName"].ToString() ?? "";
                restaurant.City = row["City"].ToString() ?? "";
                restaurant.State = row["State"].ToString() ?? "";

                restaurants.Add(restaurant);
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
    }
}