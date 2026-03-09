namespace RealTimeApp.Api.DTOs;

public class MessageDto
{
    public Guid Id { get; set; }
    public required string Content { get; set; }
    public DateTime Timestamp { get; set; }
    public required string UserId { get; set; }
    public required string Username { get; set; }
    public Guid ChatRoomId { get; set; }
}
