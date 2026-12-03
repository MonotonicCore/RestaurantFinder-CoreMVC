using Ably.PubSub;
using Ably.PubSub.Server;
using System.Text.Json;
using RestaurantFinderCore.Models;

namespace RestaurantFinderCore.Services
{
    // https://github.com/ably/ably-pubsub-dotnet
    public class AblyService
    {
        private readonly PubSubHttpClient ably;

        public AblyService(IConfiguration configuration)
        {
            string apiKey = configuration["Ably:ApiKey"] ?? throw new InvalidOperationException("Ably API key is missing");

            ably = PubSubServer.CreateHttpClient(apiKey);
        }

        public string GetChannelName(int roomID)
        {
            return $"groupdining:room:{roomID}";
        }

        public async Task<string> CreateTokenRequest(int roomID, int userID)
        {
            Dictionary<string, string[]> permissions = new()
            {
                {
                    GetChannelName(roomID),
                    new[] { "subscribe", "presence" }
                }
            };

            Capability capability = new Capability(JsonSerializer.Serialize(permissions));

            return await ably.Auth.CreateTokenRequestAsync(new TokenParams
            {
                ClientId = userID.ToString(),
                Capability = capability
            });
        }
        public async Task PublishMessage(DiningRoomMessage message)
        {
            string channelName = GetChannelName(message.RoomID);

            string json = JsonSerializer.Serialize(
                message,
                new JsonSerializerOptions(JsonSerializerDefaults.Web)
            );

            await ably.Channels.Get(channelName).PublishAsync("message-sent", json);
        }

        public async Task PublishRestaurantsChanged(int roomID)
        {
            string channelName = GetChannelName(roomID);

            await ably.Channels.Get(channelName).PublishAsync("restaurants-changed", "{}");
        }

        public async Task PublishReactionChanged(int roomID, int messageID)
        {
            string channelName = GetChannelName(roomID);
            string json = JsonSerializer.Serialize(new { messageID });

            await ably.Channels.Get(channelName).PublishAsync("reaction-changed", json);
        }

        public async Task<string> CreateCommunityTokenRequest(int userID)
        {
            Dictionary<string, string[]> permissions = new()
            {
                { "groupdining:community", new[] { "subscribe", "presence" } }
            };

            Capability capability = new Capability(JsonSerializer.Serialize(permissions));

            return await ably.Auth.CreateTokenRequestAsync(new TokenParams
            {
                ClientId = userID.ToString(),
                Capability = capability
            });
        }

    }
}