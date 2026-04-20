using Business.Abstracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Telegram.Bot.Types;

namespace Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TelegramController : ControllerBase
{
    private readonly ITelegramService _telegramService;

    public TelegramController(ITelegramService telegramService)
    {
        _telegramService = telegramService;
    }

    [AllowAnonymous]
    [HttpPost("webhook")]
    public async Task<IActionResult> Webhook([FromBody] Update update)
    {
        if (update == null)
            return Ok();

        try
        {
            await _telegramService.ProcessWebhookUpdateAsync(update);
        }
        catch (Exception ex)
        {
            // Telegram webhook hatalarında 200 dönülmezse sürekli aynı iptal (fail) request'ini gönderir.
            // Bu nedenle hata olsa bile 200 Ok dönmek iyi bir yaklaşımdır (loglamak şartıyla).
            Console.WriteLine($"Webhook Error: {ex.Message}");
        }

        return Ok();
    }
}
