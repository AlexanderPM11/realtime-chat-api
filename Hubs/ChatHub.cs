using Microsoft.AspNetCore.SignalR;
using RealTimeApp.Api.DTOs;
using RealTimeApp.Api.Services;

namespace RealTimeApp.Api.Hubs;

public class ChatHub : Hub
{
    private readonly IChatService _chatService;
    private static readonly Dictionary<string, string> ConnectedUsers = new();

    public ChatHub(IChatService chatService)
    {
        _chatService = chatService;
    }

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (ConnectedUsers.TryGetValue(Context.ConnectionId, out var username))
        {
            ConnectedUsers.Remove(Context.ConnectionId);
            await Clients.All.SendAsync("UserDisconnected", username);
        }
        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinRoom(string roomName, string username)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
        
        ConnectedUsers[Context.ConnectionId] = username;
        await _chatService.GetOrCreateUserAsync(username);
        await _chatService.GetOrCreateRoomAsync(roomName);

        await Clients.Group(roomName).SendAsync("UserConnected", username, roomName);
    }

    public async Task LeaveRoom(string roomName, string username)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomName);
        await Clients.Group(roomName).SendAsync("UserDisconnected", username, roomName);
    }

    public async Task SendMessage(SendMessageDto dto)
    {
        var message = await _chatService.SaveMessageAsync(dto);
        await Clients.Group(dto.RoomName).SendAsync("ReceiveMessage", message);
    }
}
