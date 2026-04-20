using Business.Abstracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NotificationsController : ControllerBase
{
    private readonly ITelegramService _telegramService;

    public NotificationsController(ITelegramService telegramService)
    {
        _telegramService = telegramService;
    }

    [Authorize]
    [HttpGet("telegram-link")]
    public IActionResult GetTelegramLink()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
            return Unauthorized("User is not defined or invalid token.");

        var link = _telegramService.GenerateStartLink(userId);
        return Ok(new { Link = link });
    }
}
