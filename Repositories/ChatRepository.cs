using Microsoft.EntityFrameworkCore;
using RealTimeApp.Api.Data;
using RealTimeApp.Api.Models;

namespace RealTimeApp.Api.Repositories;

public class ChatRepository : IChatRepository
{
    private readonly ChatDbContext _context;

    public ChatRepository(ChatDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetUserAsync(string username)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<User> CreateUserAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<ChatRoom?> GetRoomByNameAsync(string name)
    {
        return await _context.ChatRooms.FirstOrDefaultAsync(r => r.Name == name);
    }

    public async Task<ChatRoom> CreateRoomAsync(ChatRoom room)
    {
        _context.ChatRooms.Add(room);
        await _context.SaveChangesAsync();
        return room;
    }

    public async Task<IEnumerable<ChatRoom>> GetRoomsAsync()
    {
        return await _context.ChatRooms.OrderByDescending(r => r.CreatedAt).ToListAsync();
    }

    public async Task<Message> SaveMessageAsync(Message message)
    {
        _context.Messages.Add(message);
        await _context.SaveChangesAsync();
        return message;
    }

    public async Task<IEnumerable<Message>> GetRoomHistoryAsync(Guid roomId)
    {
        return await _context.Messages
            .Include(m => m.User)
            .Where(m => m.ChatRoomId == roomId)
            .OrderBy(m => m.Timestamp)
            .ToListAsync();
    }
}
