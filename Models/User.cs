namespace RealTimeApp.Api.Models;

public class User
{
    public required string Id { get; set; } // For example, a string username or Guid
    public required string Username { get; set; }
    public DateTime ConnectedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
