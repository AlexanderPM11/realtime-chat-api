using RealTimeApp.Api.DTOs;
using RealTimeApp.Api.Models;
using RealTimeApp.Api.Repositories;

namespace RealTimeApp.Api.Services;

public class ChatService : IChatService
{
    private readonly IChatRepository _repository;

    public ChatService(IChatRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserDto> GetOrCreateUserAsync(string username)
    {
        var user = await _repository.GetUserAsync(username);
        if (user == null)
        {
            user = new User
            {
                Id = Guid.NewGuid().ToString(),
                Username = username,
                ConnectedAt = DateTime.UtcNow
            };
            await _repository.CreateUserAsync(user);
        }

        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            ConnectedAt = user.ConnectedAt
        };
    }

    public async Task<ChatRoomDto> GetOrCreateRoomAsync(string roomName)
    {
        var room = await _repository.GetRoomByNameAsync(roomName);
        if (room == null)
        {
            room = new ChatRoom
            {
                Name = roomName,
                CreatedAt = DateTime.UtcNow
            };
            await _repository.CreateRoomAsync(room);
        }

        return new ChatRoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Description = room.Description
        };
    }

    public async Task<MessageDto> SaveMessageAsync(SendMessageDto dto)
    {
        var user = await _repository.GetUserAsync(dto.Username);
        if (user == null) throw new Exception("User not found");

        var room = await _repository.GetRoomByNameAsync(dto.RoomName);
        if (room == null) throw new Exception("Room not found");

        var message = new Message
        {
            Content = dto.Content,
            UserId = user.Id,
            ChatRoomId = room.Id,
            Timestamp = DateTime.UtcNow
        };

        await _repository.SaveMessageAsync(message);

        return new MessageDto
        {
            Id = message.Id,
            Content = message.Content,
            Timestamp = message.Timestamp,
            UserId = user.Id,
            Username = user.Username,
            ChatRoomId = room.Id
        };
    }

    public async Task<IEnumerable<ChatRoomDto>> GetRoomsAsync()
    {
        var rooms = await _repository.GetRoomsAsync();
        return rooms.Select(r => new ChatRoomDto
        {
            Id = r.Id,
            Name = r.Name,
            Description = r.Description
        });
    }

    public async Task<IEnumerable<MessageDto>> GetRoomHistoryAsync(Guid roomId)
    {
        var messages = await _repository.GetRoomHistoryAsync(roomId);
        return messages.Select(m => new MessageDto
        {
            Id = m.Id,
            Content = m.Content,
            Timestamp = m.Timestamp,
            UserId = m.UserId,
            Username = m.User?.Username ?? "Unknown",
            ChatRoomId = m.ChatRoomId
        });
    }
}
