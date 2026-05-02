using Business.Abstracts;
using Business.Concretes;
using Business.Dtos;
using AppUser = Entities.Concretes.User;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Moq;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace FiyatDedektifi.Tests.Unit.Telegram;

public class TelegramManagerTests
{
    private readonly Mock<ITelegramBotClient> _botClient = new();
    private readonly Mock<IUserService> _userService = new();
    private readonly TelegramOptions _options = new()
    {
        BotToken = "0:dummy",
        BotUserName = "test_bot",
        WebhookUrl = "https://example.test/webhook"
    };
    private readonly TelegramManager _sut;

    public TelegramManagerTests()
    {
        _sut = new TelegramManager(_botClient.Object, _userService.Object, Options.Create(_options));
    }

    // ---------- GenerateStartLink ----------

    [Fact]
    public void GenerateStartLink_returns_t_me_url_with_bot_username_and_user_id()
    {
        var userId = Guid.Parse("11111111-2222-3333-4444-555555555555");

        var link = _sut.GenerateStartLink(userId);

        link.Should().Be($"https://t.me/test_bot?start={userId}");
    }

    // ---------- ProcessWebhookUpdateAsync ----------

    [Fact]
    public async Task ProcessWebhookUpdateAsync_links_chatId_to_user_when_start_command_with_valid_guid_received()
    {
        var userId = Guid.NewGuid();
        var chatId = 987654321L;
        var existing = new AppUser { Id = userId, Email = "ali@x.com" };
        _userService.Setup(s => s.GetByIdAsync(userId)).ReturnsAsync(existing);

        var update = MakeStartUpdate(chatId, userId.ToString());

        await _sut.ProcessWebhookUpdateAsync(update);

        existing.TelegramChatId.Should().Be(chatId);
        _userService.Verify(s => s.UpdateAsync(It.Is<AppUser>(u => u.Id == userId && u.TelegramChatId == chatId)), Times.Once);
    }

    [Fact]
    public async Task ProcessWebhookUpdateAsync_does_nothing_when_start_command_has_invalid_guid()
    {
        var update = MakeStartUpdate(chatId: 1, payload: "not-a-guid");

        await _sut.ProcessWebhookUpdateAsync(update);

        _userService.Verify(s => s.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
        _userService.Verify(s => s.UpdateAsync(It.IsAny<AppUser>()), Times.Never);
    }

    [Fact]
    public async Task ProcessWebhookUpdateAsync_does_not_update_when_user_not_found()
    {
        var userId = Guid.NewGuid();
        _userService.Setup(s => s.GetByIdAsync(userId)).ReturnsAsync((AppUser?)null);

        var update = MakeStartUpdate(chatId: 1, payload: userId.ToString());

        await _sut.ProcessWebhookUpdateAsync(update);

        _userService.Verify(s => s.UpdateAsync(It.IsAny<AppUser>()), Times.Never);
    }

    [Fact]
    public async Task ProcessWebhookUpdateAsync_ignores_non_message_updates()
    {
        var update = new Update { Id = 1 }; // Type'sız update
        await _sut.ProcessWebhookUpdateAsync(update);

        _userService.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ProcessWebhookUpdateAsync_ignores_messages_without_text()
    {
        var update = new Update
        {
            Id = 1,
            Message = new Message
            {
                Chat = new Chat { Id = 1, Type = ChatType.Private },
                Text = null
            }
        };

        await _sut.ProcessWebhookUpdateAsync(update);

        _userService.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ProcessWebhookUpdateAsync_ignores_non_start_commands()
    {
        var update = new Update
        {
            Id = 1,
            Message = new Message
            {
                Chat = new Chat { Id = 1, Type = ChatType.Private },
                Text = "merhaba"
            }
        };

        await _sut.ProcessWebhookUpdateAsync(update);

        _userService.Verify(s => s.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
        _userService.Verify(s => s.UpdateAsync(It.IsAny<AppUser>()), Times.Never);
    }

    // ---------- helpers ----------

    private static Update MakeStartUpdate(long chatId, string payload) => new()
    {
        Id = 1,
        Message = new Message
        {
            Chat = new Chat { Id = chatId, Type = ChatType.Private },
            Text = $"/start {payload}"
        }
    };
}
