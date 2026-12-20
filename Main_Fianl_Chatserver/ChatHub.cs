using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Main_Fianl_Chatserver.Models;
using Main_Fianl_Chatserver.Data;
using Microsoft.EntityFrameworkCore;

namespace Main_Fianl_Chatserver.Hubs
{

    public class StoryItem
    {
        public string User { get; set; }
        public string ImageUrl { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class ChatHub : Hub
    {

        private readonly ChatDbContext _context;

        public ChatHub(ChatDbContext context)
        {
            _context = context;
        }

        /* =============================
           CONNECTION STORAGE
        ============================= */

        private static readonly ConcurrentDictionary<string, string> ConnectionMap
            = new();

        private static readonly ConcurrentDictionary<string, HashSet<string>> UserConnections
            = new();

        /* =============================
           STORIES
        ============================= */

        private static readonly List<StoryItem> _stories = new();

        private static readonly List<StoryItem> _privateStories = new();

        private static readonly ConcurrentDictionary<string, HashSet<string>> _closeFriends
            = new();

        /* =============================
           LOGIN
        ============================= */

     public async Task Login(string username)
{
    if (string.IsNullOrWhiteSpace(username))
        return;

    ConnectionMap[Context.ConnectionId] = username;

    UserConnections.AddOrUpdate(
        username,
        new HashSet<string> { Context.ConnectionId },
        (key, existing) =>
        {
            existing.Add(Context.ConnectionId);
            return existing;
        });

    await UpdateUsers();

    // 🔥 ADD THIS
    await GetPrivateStories(username);
}

        /* =============================
           DISCONNECT
        ============================= */

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            if (ConnectionMap.TryRemove(Context.ConnectionId, out var username))
            {
                if (UserConnections.TryGetValue(username, out var connections))
                {
                    connections.Remove(Context.ConnectionId);

                    if (!connections.Any())
                        UserConnections.TryRemove(username, out _);
                }

                await UpdateUsers();
            }

            await base.OnDisconnectedAsync(exception);
        }

        /* =============================
           UPDATE ONLINE USERS
        ============================= */

        private async Task UpdateUsers()
        {
            var users = UserConnections.Keys.ToList();

            await Clients.All.SendAsync("UserList", users);
        }

        /* =============================
           GLOBAL MESSAGE
        ============================= */

        public async Task SendGlobalMessage(string username, string message)
        {
            await Clients.All.SendAsync("ReceiveGlobalMessage", username, message);
        }

        /* =============================
           PRIVATE MESSAGE
        ============================= */

        public async Task SendPrivateMessage(string fromUser, string toUser, string message)
        {

            var msg = new Message
            {
                FromUser = fromUser,
                ToUser = toUser,
                Content = message,
                SentAt = DateTime.UtcNow
            };

            _context.Messages.Add(msg);
            await _context.SaveChangesAsync();

            if (UserConnections.TryGetValue(toUser, out var targetConnections))
            {
                foreach (var conn in targetConnections)
                {
                    await Clients.Client(conn)
                        .SendAsync("ReceivePrivateMessage", fromUser, toUser, message);
                }
            }

            if (UserConnections.TryGetValue(fromUser, out var senderConnections))
            {
                foreach (var conn in senderConnections)
                {
                    await Clients.Client(conn)
                        .SendAsync("ReceivePrivateMessage", fromUser, toUser, message);
                }
            }
        }

        /* =============================
           PUBLIC STORIES
        ============================= */

        public async Task UploadStory(string username, string imageUrl)
        {
            var story = new StoryItem
            {
                User = username,
                ImageUrl = imageUrl,
                Timestamp = DateTime.UtcNow
            };

            _stories.Add(story);

            await SendStories();
            //await GetPrivateStories(username);
        }

        public async Task GetStories()
        {
            await SendStories();
        }

        private async Task SendStories()
        {
            var validStories = _stories
                .Where(s => s.Timestamp > DateTime.UtcNow.AddHours(-24))
                .ToList();

            await Clients.All.SendAsync("StoryList", validStories);
        }

        /* =============================
           CLOSE FRIENDS
        ============================= */

     public async Task AddCloseFriend(string owner, string friend)
{
    _closeFriends.AddOrUpdate(
        owner,
        new HashSet<string> { friend },
        (key, existing) =>
        {
            existing.Add(friend);
            return existing;
        });

    // refresh UI for caller
    await Clients.Caller.SendAsync("CloseFriendUpdated");

    // notify friend (optional)
    if (UserConnections.TryGetValue(friend, out var connections))
    {
        foreach (var conn in connections)
        {
            await Clients.Client(conn)
                .SendAsync("YouAreCloseFriendOf", owner);
        }
    }
}

        /* =============================
           PRIVATE STORIES
        ============================= */

        public async Task UploadPrivateStory(string username, string imageUrl)
        {
            var story = new StoryItem
            {
                User = username,
                ImageUrl = imageUrl,
                Timestamp = DateTime.UtcNow
            };

            _privateStories.Add(story);

            if (!_closeFriends.ContainsKey(username))
                return;

            var allowedUsers = _closeFriends[username];

            foreach (var friend in allowedUsers)
            {
                if (UserConnections.TryGetValue(friend, out var connections))
                {
                    foreach (var conn in connections)
                    {
                        await Clients.Client(conn)
                            .SendAsync("ReceivePrivateStory", story);
                    }
                }
            }
        }

    public async Task GetPrivateStories(string username)
{
    var visibleStories = _privateStories
        .Where(s =>
            _closeFriends.ContainsKey(s.User) &&
            _closeFriends[s.User].Contains(username) &&
            s.Timestamp > DateTime.UtcNow.AddHours(-24))
        .ToList();

    await Clients.Caller.SendAsync("PrivateStoryList", visibleStories);
}
public async Task GetCloseFriendUsers()
{
    var users = UserConnections.Keys.ToList();

    await Clients.Caller.SendAsync("UserListForCloseFriends", users);
}

// send to close friends

    }
}