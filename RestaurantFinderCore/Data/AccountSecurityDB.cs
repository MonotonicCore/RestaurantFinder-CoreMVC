using System.Data;
using Microsoft.Data.SqlClient;
using RestaurantFinderCore.Helpers;
using RestaurantFinderCore.Models;

namespace RestaurantFinderCore.Data
{
    public class AccountSecurityDB
    {
        private readonly DBConnect db;

        public AccountSecurityDB(DBConnect db)
        {
            this.db = db;
        }

        public int RegisterUser(User user, AccountSecurity security)
        {
            SqlCommand cmd = new SqlCommand("TP_UserRegisterSecure");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Password", user.PasswordHash);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@UserType", user.UserType);
            cmd.Parameters.AddWithValue("@Answer1Hash", security.Answer1Hash);
            cmd.Parameters.AddWithValue("@Answer2Hash", security.Answer2Hash);
            cmd.Parameters.AddWithValue("@Answer3Hash", security.Answer3Hash);

            DataSet ds = db.GetDataSet(cmd);

            return Convert.ToInt32(ds.Tables[0].Rows[0]["UserID"]);
        }

        public AccountSecurity? GetSecurity(int userID)
        {
            SqlCommand cmd = new SqlCommand("TP_AccountSecurityGet");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userID);

            return ReadSecurity(db.GetDataSet(cmd));
        }

        public bool BeginChallenge(
            int userID,
            Guid challengeID,
            string purpose,
            string codeHash,
            int? question)
        {
            SqlCommand cmd = new SqlCommand("TP_AccountChallengeBegin");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@ChallengeID", challengeID);
            cmd.Parameters.AddWithValue("@ChallengePurpose", purpose);
            cmd.Parameters.AddWithValue("@VerificationCodeHash", codeHash);
            cmd.Parameters.AddWithValue("@SelectedQuestion",
                (object?)question ?? DBNull.Value);

            DataSet ds = db.GetDataSet(cmd);

            return Convert.ToInt32(
                ds.Tables[0].Rows[0]["AffectedRows"]) > 0;
        }

        public AccountSecurity? TryChallenge(Guid challengeID, string purpose)
        {
            SqlCommand cmd = new SqlCommand("TP_AccountChallengeTry");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ChallengeID", challengeID);
            cmd.Parameters.AddWithValue("@ChallengePurpose", purpose);

            return ReadSecurity(db.GetDataSet(cmd));
        }

        public bool CompleteChallenge(
            Guid challengeID, string purpose, string? passwordHash = null)
        {
            SqlCommand cmd = new SqlCommand("TP_AccountChallengeComplete");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ChallengeID", challengeID);
            cmd.Parameters.AddWithValue("@ChallengePurpose", purpose);
            cmd.Parameters.AddWithValue("@PasswordHash",
                (object?)passwordHash ?? DBNull.Value);

            DataSet ds = db.GetDataSet(cmd);

            return Convert.ToInt32(
                ds.Tables[0].Rows[0]["AffectedRows"]) > 0;
        }

        private AccountSecurity? ReadSecurity(DataSet ds)
        {
            if (ds.Tables[0].Rows.Count == 0)
                return null;

            DataRow row = ds.Tables[0].Rows[0];

            return new AccountSecurity
            {
                UserID = Convert.ToInt32(row["UserID"]),
                Answer1Hash = row["Answer1Hash"].ToString() ?? "",
                Answer2Hash = row["Answer2Hash"].ToString() ?? "",
                Answer3Hash = row["Answer3Hash"].ToString() ?? "",
                EmailVerified = Convert.ToBoolean(row["EmailVerified"]),

                ChallengeID = row["ChallengeID"] == DBNull.Value
                    ? null : (Guid)row["ChallengeID"],

                ChallengePurpose = row["ChallengePurpose"].ToString(),
                VerificationCodeHash = row["VerificationCodeHash"].ToString(),

                CodeExpiration = row["CodeExpiration"] == DBNull.Value
                    ? null : Convert.ToDateTime(row["CodeExpiration"]),

                SelectedQuestion = row["SelectedQuestion"] == DBNull.Value
                    ? null : Convert.ToInt32(row["SelectedQuestion"]),

                FailedAttempts = Convert.ToInt32(row["FailedAttempts"])
            };
        }
        public AccountSecurity? GetChallenge(Guid challengeID)
        {
            SqlCommand cmd = new SqlCommand("TP_AccountChallengeGet");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ChallengeID", challengeID);

            return ReadSecurity(db.GetDataSet(cmd));
        }

        public List<string> GetUsernamesByEmail(string email)
        {
            SqlCommand cmd = new SqlCommand("TP_UserGetByEmail");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Email", email);

            DataSet ds = db.GetDataSet(cmd);

            List<string> usernames = new();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                usernames.Add(row["Username"].ToString() ?? "");
            }

            return usernames;
        }
    }
}