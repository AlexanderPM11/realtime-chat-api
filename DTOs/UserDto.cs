namespace RealTimeApp.Api.DTOs;

public class UserDto
{
    public required string Id { get; set; }
    public required string Username { get; set; }
    public DateTime ConnectedAt { get; set; }
}
