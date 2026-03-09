using Microsoft.AspNetCore.Mvc;
using RealTimeApp.Api.Services;

namespace RealTimeApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatService _chatService;

    public ChatController(IChatService chatService)
    {
        _chatService = chatService;
    }

    [HttpGet("rooms")]
    public async Task<IActionResult> GetRooms()
    {
        var rooms = await _chatService.GetRoomsAsync();
        return Ok(rooms);
    }

    [HttpGet("history/{roomId}")]
    public async Task<IActionResult> GetHistory(Guid roomId)
    {
        var history = await _chatService.GetRoomHistoryAsync(roomId);
        return Ok(history);
    }

    // A mock endpoint to just get active users if needed, 
    // though SignalR manages realtime presence.
    [HttpGet("users")]
    public IActionResult GetUsers()
    {
        // For simplicity, we can just return a success indicating the endpoint exists
        // A true implementation might query active connections from a distributed cache or DB.
        return Ok(new { Message = "Users are managed via SignalR presence." });
    }
}
