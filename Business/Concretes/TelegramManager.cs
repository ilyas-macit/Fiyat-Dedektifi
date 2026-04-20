using Business.Abstracts;
using Business.Dtos;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Business.Concretes;

public class TelegramManager : ITelegramService
{
    private readonly ITelegramBotClient _botClient;
    private readonly IUserService _userService;
    private readonly TelegramOptions _options;

    public TelegramManager(ITelegramBotClient botClient, IUserService userService, IOptions<TelegramOptions> options)
    {
        _botClient = botClient;
        _userService = userService;
        _options = options.Value;
    }

    public string GenerateStartLink(Guid userId)
    {
        return $"https://t.me/{_options.BotUserName}?start={userId}";
    }

    public async Task ProcessWebhookUpdateAsync(Update update)
    {
        // Yalnızca normal mesajları ve "/" ile başlayan komutları işleyelim
        if (update.Type != UpdateType.Message || update.Message == null || update.Message.Text == null)
            return;

        var text = update.Message.Text;
        var chatId = update.Message.Chat.Id;

        // "/start {UserId}" formatını kontrol et
        if (text.StartsWith("/start "))
        {
            var parts = text.Split(' ');
            if (parts.Length > 1 && Guid.TryParse(parts[1], out Guid userId))
            {
                var user = await _userService.GetByIdAsync(userId);
                if (user != null)
                {
                    user.TelegramChatId = chatId;
                    await _userService.UpdateAsync(user);

                    await SendMessageAsync(chatId, "✅ Bildirimleriniz başarıyla aktif edildi! Artık Fiyat Dedektifi'nden gelen güncellemeleri buradan takip edebilirsiniz.");
                }
                else
                {
                    await SendMessageAsync(chatId, "Kullanıcı bulunamadı veya geçersiz bir ID ile giriş yaptınız.");
                }
            }
        }
    }

    public async Task SendMessageAsync(long chatId, string message)
    {
        await _botClient.SendMessage(
            chatId: chatId,
            text: message
        );
    }
}
