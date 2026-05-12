using Business.Abstracts;
using Business.Concretes;
using Business.Scraping.Abstracts;
using Business.Scraping.Concretes;
using Microsoft.Extensions.DependencyInjection;

namespace Business;

public static class BusinessServiceRegistration
{
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => 
        {
            cfg.AddProfile<Business.Profiles.MappingProfile>();
        });
        
        services.AddScoped<IUserService, UserManager>();
        services.AddScoped<IProductService, ProductManager>();
        services.AddScoped<IProductRuleService, ProductRuleManager>();
        services.AddScoped<IProductSourceService, ProductSourceManager>();
        services.AddScoped<IPriceLogService, PriceLogManager>();
        services.AddScoped<INotificationLogService, NotificationLogManager>();
        
        services.AddScoped<Business.Rules.IRuleStrategy, Business.Rules.TargetPriceRuleStrategy>();
        services.AddScoped<Business.Rules.IRuleStrategy, Business.Rules.PercentageDropRuleStrategy>();
        services.AddScoped<Business.Rules.IRuleStrategy, Business.Rules.EveryChangeRuleStrategy>();
        services.AddScoped<Business.Rules.IRuleStrategyResolver, Business.Rules.RuleStrategyResolver>();
        
        services.AddScoped<IAuthService, AuthManager>();
        services.AddScoped<Core.Security.Jwt.ITokenHelper, Core.Security.Jwt.JwtHelper>();

        services.AddHttpClient<IScraperService, TrendyolScraper>();
        services.AddHttpClient<IScraperService, AmazonScraper>();
        services.AddHttpClient<IScraperService, HepsiburadaScraper>();
        services.AddScoped<IScraperResolver, ScraperResolver>();
        
        services.AddHttpClient("telegram_bot_client")
            .AddTypedClient<Telegram.Bot.ITelegramBotClient>((httpClient, sp) =>
            {
                var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<Business.Dtos.TelegramOptions>>().Value;
                Telegram.Bot.TelegramBotClientOptions botOptions = new(options.BotToken);
                return new Telegram.Bot.TelegramBotClient(botOptions, httpClient);
            });

        services.AddScoped<ITelegramService, TelegramManager>();
        
        services.AddHostedService<Business.BackgroundServices.PriceMonitorWorker>();

        return services;
    }
}
