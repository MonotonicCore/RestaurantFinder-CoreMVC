using Microsoft.Data.SqlClient;
using RestaurantFinderCore.Helpers;
using RestaurantFinderCore.Models;
using System.Data;
using System.Text.Json;

namespace RestaurantFinderCore.Data
{
    public class GroupDiningDB
    {
        private readonly DBConnect db;

        public GroupDiningDB(DBConnect db)
        {
            this.db = db;
        }

        public int CreateDiningRoom(DiningRoom room)
        {
            SqlCommand cmd = new SqlCommand("CreateDiningRoom");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@HostUserID", room.HostUserID);
            cmd.Parameters.AddWithValue("@RoomName", room.RoomName);
            cmd.Parameters.AddWithValue("@RoomDescription", (object?)room.RoomDescription ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DiningLocation", room.DiningLocation);
            cmd.Parameters.AddWithValue("@CuisineID", (object?)room.CuisineID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Budget", room.Budget);
            cmd.Parameters.AddWithValue("@MaxParticipants", room.MaxParticipants);
            cmd.Parameters.AddWithValue("@IsPublic", room.IsPublic);
            cmd.Parameters.AddWithValue("@RoomCode", room.RoomCode);

            DataSet ds = db.GetDataSet(cmd);

            return Convert.ToInt32(ds.Tables[0].Rows[0]["RoomID"]);
        }

        public int JoinDiningRoom(string roomCode, int userID)
        {
            SqlCommand cmd = new SqlCommand("JoinDiningRoom");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RoomCode", roomCode);
            cmd.Parameters.AddWithValue("@UserID", userID);

            DataSet ds = db.GetDataSet(cmd);

            return Convert.ToInt32(ds.Tables[0].Rows[0]["RoomID"]);
        }

        public int JoinPublicDiningRoom(int roomID, int userID)
        {
            SqlCommand cmd = new SqlCommand("JoinPublicDiningRoom");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RoomID", roomID);
            cmd.Parameters.AddWithValue("@UserID", userID);

            DataSet ds = db.GetDataSet(cmd);

            return Convert.ToInt32(ds.Tables[0].Rows[0]["RoomID"]);
        }

        public void LeaveDiningRoom(int roomID, int userID)
        {
            SqlCommand cmd = new SqlCommand("LeaveDiningRoom");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RoomID", roomID);
            cmd.Parameters.AddWithValue("@UserID", userID);

            db.DoUpdate(cmd);
        }

        public DiningRoom? GetDiningRoom(int roomID, int userID)
        {
            SqlCommand cmd = new SqlCommand("GetDiningRoom");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RoomID", roomID);
            cmd.Parameters.AddWithValue("@UserID", userID);

            DataSet ds = db.GetDataSet(cmd);

            if (ds.Tables[0].Rows.Count == 0)
            {
                return null;
            }

            DataRow row = ds.Tables[0].Rows[0];

            DiningRoom room = new DiningRoom
            {
                RoomID = Convert.ToInt32(row["RoomID"]),
                HostUserID = Convert.ToInt32(row["HostUserID"]),
                HostUsername = row["HostUsername"].ToString() ?? "",

                RoomName = row["RoomName"].ToString() ?? "",
                RoomDescription = row["RoomDescription"].ToString(),
                DiningLocation = row["DiningLocation"].ToString() ?? "",

                CuisineID = row["CuisineID"] == DBNull.Value ? null : Convert.ToInt32(row["CuisineID"]),
                CuisineName = row["CuisineName"].ToString() ?? "",
                Budget = row["Budget"].ToString() ?? "",

                MaxParticipants = Convert.ToInt32(row["MaxParticipants"]),
                IsPublic = Convert.ToBoolean(row["IsPublic"]),
                RoomCode = row["RoomCode"].ToString() ?? "",

                CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                IsActive = Convert.ToBoolean(row["IsActive"])
            };

            return room;
        }
        public List<DiningRoomParticipant> GetDiningRoomParticipants(int roomID, int userID)
        {
            SqlCommand cmd = new SqlCommand("GetDiningRoomParticipants");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RoomID", roomID);
            cmd.Parameters.AddWithValue("@UserID", userID);

            DataSet ds = db.GetDataSet(cmd);

            List<DiningRoomParticipant> participants = new();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                DiningRoomParticipant participant = new DiningRoomParticipant
                {
                    UserID = Convert.ToInt32(row["UserID"]),
                    Username = row["Username"].ToString() ?? "",
                    JoinedAt = Convert.ToDateTime(row["JoinedAt"]),
                    IsHost = Convert.ToBoolean(row["IsHost"])
                };

                participants.Add(participant);
            }

            return participants;
        }

        public List<DiningRoom> GetPublicDiningRooms(int offset = 0)
        {
            SqlCommand cmd = new SqlCommand("GetPublicDiningRooms");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Offset", offset);

            DataSet ds = db.GetDataSet(cmd);

            List<DiningRoom> rooms = new();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                DiningRoom room = new DiningRoom
                {
                    RoomID = Convert.ToInt32(row["RoomID"]),
                    RoomName = row["RoomName"].ToString() ?? "",
                    RoomDescription = row["RoomDescription"].ToString(),
                    DiningLocation = row["DiningLocation"].ToString() ?? "",

                    Budget = row["Budget"].ToString() ?? "",
                    CuisineName = row["CuisineName"].ToString() ?? "",
                    HostUsername = row["HostUsername"].ToString() ?? "",

                    MaxParticipants = Convert.ToInt32(row["MaxParticipants"]),
                    ParticipantCount = Convert.ToInt32(row["ParticipantCount"]),
                    CreatedAt = Convert.ToDateTime(row["CreatedAt"]),

                    IsPublic = true,
                    IsActive = true
                };

                rooms.Add(room);
            }

            return rooms;
        }

        public DiningRoomMessage SendDiningRoomMessage(int roomID, int userID, string content)
        {
            SqlCommand cmd = new SqlCommand("SendDiningRoomMessage");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RoomID", roomID);
            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@Content", content);

            DataSet ds = db.GetDataSet(cmd);

            DataRow row = ds.Tables[0].Rows[0];

            DiningRoomMessage message = new DiningRoomMessage
            {
                MessageID = Convert.ToInt32(row["MessageID"]),
                RoomID = Convert.ToInt32(row["RoomID"]),
                UserID = Convert.ToInt32(row["UserID"]),

                Username = row["Username"].ToString() ?? "",
                Content = row["Content"].ToString() ?? "",

                SentAt = Convert.ToDateTime(row["SentAt"])
            };

            return message;
        }

        public List<DiningRoomMessage> GetDiningRoomMessages(int roomID, int userID, int? beforeMessageID = null)
        {
            SqlCommand cmd = new SqlCommand("GetDiningRoomMessages");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RoomID", roomID);
            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@BeforeMessageID", (object?)beforeMessageID ?? DBNull.Value);

            DataSet ds = db.GetDataSet(cmd);

            List<DiningRoomMessage> messages = new();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                DiningRoomMessage message = new DiningRoomMessage
                {
                    MessageID = Convert.ToInt32(row["MessageID"]),
                    RoomID = Convert.ToInt32(row["RoomID"]),
                    UserID = Convert.ToInt32(row["UserID"]),

                    Username = row["Username"].ToString() ?? "",
                    Content = row["Content"].ToString() ?? "",

                    SentAt = Convert.ToDateTime(row["SentAt"])
                };

                messages.Add(message);
            }

            return messages;
        }

        public DiningRoomReaction SetDiningRoomReaction(int roomID, int messageID, int userID, string reactionType, bool isReacted)
        {
            SqlCommand cmd = new SqlCommand("SetDiningRoomReaction");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RoomID", roomID);
            cmd.Parameters.AddWithValue("@MessageID", messageID);
            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@ReactionType", reactionType);
            cmd.Parameters.AddWithValue("@IsReacted", isReacted);

            DataSet ds = db.GetDataSet(cmd);

            DataRow row = ds.Tables[0].Rows[0];

            DiningRoomReaction reaction = new DiningRoomReaction
            {
                MessageID = Convert.ToInt32(row["MessageID"]),
                ReactionType = row["ReactionType"].ToString() ?? "",
                ReactionCount = Convert.ToInt32(row["ReactionCount"]),
                IsReacted = Convert.ToBoolean(row["IsReacted"])
            };

            return reaction;
        }

        public List<DiningRoomReaction> GetDiningRoomReactions(int roomID, int userID, int? beforeMessageID = null)
        {
            SqlCommand cmd = new SqlCommand("GetDiningRoomReactions");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RoomID", roomID);
            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@BeforeMessageID", (object?)beforeMessageID ?? DBNull.Value);

            DataSet ds = db.GetDataSet(cmd);

            List<DiningRoomReaction> reactions = new();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                DiningRoomReaction reaction = new DiningRoomReaction
                {
                    MessageID = Convert.ToInt32(row["MessageID"]),
                    ReactionType = row["ReactionType"].ToString() ?? "",
                    ReactionCount = Convert.ToInt32(row["ReactionCount"]),
                    IsReacted = Convert.ToBoolean(row["IsReacted"])
                };

                reactions.Add(reaction);
            }

            return reactions;
        }

        public void SuggestDiningRoomRestaurant(int roomID, int restaurantID, int userID)
        {
            SqlCommand cmd = new SqlCommand("SuggestDiningRoomRestaurant");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RoomID", roomID);
            cmd.Parameters.AddWithValue("@RestaurantID", restaurantID);
            cmd.Parameters.AddWithValue("@UserID", userID);

            db.DoUpdate(cmd);
        }

        public void SetDiningRoomVote(int roomID, int restaurantID, int userID, bool isVoted)
        {
            SqlCommand cmd = new SqlCommand("SetDiningRoomVote");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RoomID", roomID);
            cmd.Parameters.AddWithValue("@RestaurantID", restaurantID);
            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@IsVoted", isVoted);

            db.DoUpdate(cmd);
        }

        public List<DiningRoomRestaurant> GetDiningRoomRestaurants(int roomID, int userID)
        {
            SqlCommand cmd = new SqlCommand("GetDiningRoomRestaurants");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RoomID", roomID);
            cmd.Parameters.AddWithValue("@UserID", userID);

            DataSet ds = db.GetDataSet(cmd);

            List<DiningRoomRestaurant> restaurants = new();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                DiningRoomRestaurant restaurant = new DiningRoomRestaurant
                {
                    RestaurantID = Convert.ToInt32(row["RestaurantID"]),
                    RestaurantName = row["RestaurantName"].ToString() ?? "",

                    City = row["City"].ToString() ?? "",
                    State = row["State"].ToString() ?? "",
                    ImageURL = row["ImageURL"] == DBNull.Value ? null : row["ImageURL"].ToString(),

                    SuggestedBy = Convert.ToInt32(row["SuggestedBy"]),
                    SuggestedByUsername = row["SuggestedByUsername"].ToString() ?? "",
                    SuggestedAt = Convert.ToDateTime(row["SuggestedAt"]),

                    Votes = Convert.ToInt32(row["Votes"]),
                    IsVoted = Convert.ToBoolean(row["IsVoted"])
                };

                restaurants.Add(restaurant);
            }

            return restaurants;
        }
        public Dictionary<int, string> GetDiningRoomCuisines()
        {
            SqlCommand cmd = new SqlCommand("GetDiningRoomCuisines");
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = db.GetDataSet(cmd);

            Dictionary<int, string> cuisines = new();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                int cuisineID = Convert.ToInt32(row["CuisineID"]);
                string cuisineName = row["CuisineName"].ToString() ?? "";

                cuisines.Add(cuisineID, cuisineName);
            }

            return cuisines;
        }

        public List<DiningRoomRestaurantOption> SearchDiningRoomRestaurants(string search)
        {
            SqlCommand cmd = new SqlCommand("SearchDiningRoomRestaurants");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Search", search);

            DataSet ds = db.GetDataSet(cmd);

            List<DiningRoomRestaurantOption> restaurants = new();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                DiningRoomRestaurantOption restaurant = new DiningRoomRestaurantOption
                {
                    RestaurantID = Convert.ToInt32(row["RestaurantID"]),
                    RestaurantName = row["RestaurantName"].ToString() ?? "",

                    City = row["City"].ToString() ?? "",
                    State = row["State"].ToString() ?? ""
                };

                restaurants.Add(restaurant);
            }

            return restaurants;
        }

        public int GetPublicDiningRoomCount()
        {
            SqlCommand cmd = new SqlCommand("GetPublicDiningRoomCount");
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = db.GetDataSet(cmd);

            return Convert.ToInt32(ds.Tables[0].Rows[0]["RoomCount"]);
        }

        public void SaveDiningPreferences(int userID, DiningPreferences preferences)
        {
            string json = JsonSerializer.Serialize(preferences);

            SqlCommand cmd = new SqlCommand("SaveDiningPreferences");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@PreferencesJSON", json);

            db.GetDataSet(cmd);
        }

        public DiningPreferences GetDiningPreferences(int userID)
        {
            SqlCommand cmd = new SqlCommand("GetDiningPreferences");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userID);

            DataSet ds = db.GetDataSet(cmd);

            if (ds.Tables[0].Rows.Count == 0)
            {
                return new DiningPreferences();
            }

            string json = ds.Tables[0].Rows[0]["PreferencesJSON"].ToString() ?? "";

            return JsonSerializer.Deserialize<DiningPreferences>(json) ?? new DiningPreferences();
        }

        public int GetActiveDiningDiscussionCount()
        {
            SqlCommand cmd = new SqlCommand("GetActiveDiningDiscussionCount");
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = db.GetDataSet(cmd);

            return Convert.ToInt32(ds.Tables[0].Rows[0]["DiscussionCount"]);
        }

        public List<RecentDiningDiscussion> GetRecentDiningDiscussions()
        {
            SqlCommand cmd = new SqlCommand("GetRecentDiningDiscussions");
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet ds = db.GetDataSet(cmd);

            List<RecentDiningDiscussion> discussions = new List<RecentDiningDiscussion>();

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                RecentDiningDiscussion discussion = new RecentDiningDiscussion
                {
                    RoomID = Convert.ToInt32(row["RoomID"]),
                    RoomName = row["RoomName"].ToString() ?? "",
                    DiningLocation = row["DiningLocation"].ToString() ?? "",

                    MessageCount = Convert.ToInt32(row["MessageCount"]),
                    LastMessageAt = Convert.ToDateTime(row["LastMessageAt"])
                };

                discussions.Add(discussion);
            }

            return discussions;
        }

    }
}