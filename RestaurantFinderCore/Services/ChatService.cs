using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using RestaurantFinderCore.Models;

namespace RestaurantFinderCore.Services
{
    public class ChatService
    {
        private readonly ConcurrentDictionary<
            Guid, (int RestaurantID, WebSocket Socket)> connections = new();

        private readonly SemaphoreSlim sendLock = new(1);

        public async Task HandleConnection(
            WebSocket socket, int restaurantID, string username)
        {
            Guid connectionID = Guid.NewGuid();

            connections.TryAdd(connectionID, (restaurantID, socket));

            byte[] buffer = new byte[4096];

            try
            {
                while (socket.State == WebSocketState.Open)
                {
                    using MemoryStream stream = new();
                    WebSocketReceiveResult result;

                    do
                    {
                        result = await socket.ReceiveAsync(
                            new ArraySegment<byte>(buffer),
                            CancellationToken.None);

                        if (result.MessageType == WebSocketMessageType.Close)
                            return;

                        if (result.MessageType != WebSocketMessageType.Text ||
                            stream.Length + result.Count > 4096)
                        {
                            socket.Abort();
                            return;
                        }

                        stream.Write(buffer, 0, result.Count);

                    } while (!result.EndOfMessage);

                    string message = Encoding.UTF8
                        .GetString(stream.ToArray()).Trim();

                    if (message.Length == 0 || message.Length > 500)
                        continue;

                    ChatMessage chatMessage = new ChatMessage
                    {
                        RestaurantID = restaurantID,
                        Username = username,
                        Message = message,
                        Timestamp = DateTime.UtcNow
                    };

                    await BroadcastMessage(chatMessage);
                }
            }
            catch (WebSocketException)
            {
                socket.Abort();
            }
            finally
            {
                await sendLock.WaitAsync();

                try
                {
                    connections.TryRemove(connectionID, out _);

                    if (socket.State == WebSocketState.CloseReceived)
                    {
                        using var timeout = new CancellationTokenSource(
                            TimeSpan.FromSeconds(5));

                        await socket.CloseOutputAsync(
                            WebSocketCloseStatus.NormalClosure,
                            "Disconnected",
                            timeout.Token);
                    }
                }
                catch (WebSocketException)
                {
                    socket.Abort();
                }
                catch (OperationCanceledException)
                {
                    socket.Abort();
                }
                finally
                {
                    sendLock.Release();
                }
            }
        }

        private async Task BroadcastMessage(ChatMessage message)
        {
            string json = JsonSerializer.Serialize(message);
            byte[] data = Encoding.UTF8.GetBytes(json);

            await sendLock.WaitAsync();

            try
            {
                foreach (var connection in connections.Values)
                {
                    if (connection.RestaurantID != message.RestaurantID ||
                        connection.Socket.State != WebSocketState.Open)
                    {
                        continue;
                    }

                    try
                    {
                        using var timeout = new CancellationTokenSource(
                            TimeSpan.FromSeconds(5));

                        await connection.Socket.SendAsync(
                            new ArraySegment<byte>(data),
                            WebSocketMessageType.Text,
                            true,
                            timeout.Token);
                    }
                    catch (WebSocketException)
                    {
                        connection.Socket.Abort();
                    }
                    catch (OperationCanceledException)
                    {
                        connection.Socket.Abort();
                    }
                }
            }
            finally
            {
                sendLock.Release();
            }
        }
    }
}