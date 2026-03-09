namespace RealTimeApp.Api.DTOs;

public class SendMessageDto
{
    public required string Content { get; set; }
    public required string Username { get; set; }
    public required string RoomName { get; set; }
}
