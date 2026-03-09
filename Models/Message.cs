namespace RealTimeApp.Api.Models;

public class Message
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Content { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Foreign Keys
    public required string UserId { get; set; }
    public Guid ChatRoomId { get; set; }

    // Navigation properties
    public User? User { get; set; }
    public ChatRoom? ChatRoom { get; set; }
}
