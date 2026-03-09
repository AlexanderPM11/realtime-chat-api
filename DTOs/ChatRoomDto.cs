namespace RealTimeApp.Api.DTOs;

public class ChatRoomDto
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
}
