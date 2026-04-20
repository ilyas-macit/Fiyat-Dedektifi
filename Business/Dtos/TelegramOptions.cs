namespace Business.Dtos;

public class TelegramOptions
{
    public string BotToken { get; set; } = string.Empty;
    public string BotUserName { get; set; } = string.Empty;
    public string WebhookUrl { get; set; } = string.Empty;
}
