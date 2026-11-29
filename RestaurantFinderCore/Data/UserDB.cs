using System.Data;
using Microsoft.Data.SqlClient;
using RestaurantFinderCore.Helpers;
using RestaurantFinderCore.Models;

namespace RestaurantFinderCore.Data
{
    public class UserDB
    {
        private readonly DBConnect db;

        public UserDB(DBConnect db)
        {
            this.db = db;
        }

        public int AddUser(User user)
        {
            SqlCommand cmd = new SqlCommand("sp_UserAdd");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Password", user.PasswordHash);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@UserType", user.UserType);

            return db.DoUpdate(cmd);
        }

        public User? GetUserByUsername(string username)
        {
            SqlCommand cmd = new SqlCommand("sp_UserGetByUsername");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", username);

            DataSet ds = db.GetDataSet(cmd);

            if (ds.Tables[0].Rows.Count == 0)
            {
                return null;
            }

            DataRow row = ds.Tables[0].Rows[0];

            User user = new User();

            user.UserID = Convert.ToInt32(row["UserID"]);
            user.Username = row["Username"].ToString() ?? "";
            user.Email = row["Email"].ToString() ?? "";
            user.PasswordHash = row["Password"].ToString() ?? "";
            user.UserType = row["UserType"].ToString() ?? "";

            return user;
        }

    }


}