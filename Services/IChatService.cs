using RealTimeApp.Api.DTOs;

namespace RealTimeApp.Api.Services;

public interface IChatService
{
    Task<UserDto> GetOrCreateUserAsync(string username);
    Task<ChatRoomDto> GetOrCreateRoomAsync(string roomName);
    Task<MessageDto> SaveMessageAsync(SendMessageDto dto);
    Task<IEnumerable<ChatRoomDto>> GetRoomsAsync();
    Task<IEnumerable<MessageDto>> GetRoomHistoryAsync(Guid roomId);
}
