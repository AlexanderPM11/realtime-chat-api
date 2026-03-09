namespace RealTimeApp.Api.Models;

public class ChatRoom
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
