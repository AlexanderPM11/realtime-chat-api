using RealTimeApp.Api.Models;

namespace RealTimeApp.Api.Repositories;

public interface IChatRepository
{
    Task<User?> GetUserAsync(string username);
    Task<User> CreateUserAsync(User user);
    Task<ChatRoom?> GetRoomByNameAsync(string name);
    Task<ChatRoom> CreateRoomAsync(ChatRoom room);
    Task<IEnumerable<ChatRoom>> GetRoomsAsync();
    Task<Message> SaveMessageAsync(Message message);
    Task<IEnumerable<Message>> GetRoomHistoryAsync(Guid roomId);
}
