using Telegram.Bot.Types;

namespace Business.Abstracts;

public interface ITelegramService
{
    string GenerateStartLink(Guid userId);
    Task ProcessWebhookUpdateAsync(Update update);
    Task SendMessageAsync(long chatId, string message);
}
