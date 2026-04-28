using Business.Abstracts;
using Business.Scraping.Abstracts;
using Entities.Concretes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Business.BackgroundServices;

public class PriceMonitorWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<PriceMonitorWorker> _logger;

    public PriceMonitorWorker(IServiceProvider serviceProvider, ILogger<PriceMonitorWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Fiyat Takip Servisi başlatıldı.");

        // Hemen başlar ve periyodik olarak devam eder. 
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await MonitorPricesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fiyat takibi sırasında beklenmeyen bir hata oluştu.");
            }

            // 30 dakikada bir çalıştır
            await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
        }
    }

    private async Task MonitorPricesAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Fiyat taraması başlıyor...");

        using var scope = _serviceProvider.CreateScope();
        var productService = scope.ServiceProvider.GetRequiredService<IProductService>();
        var scraperResolver = scope.ServiceProvider.GetRequiredService<IScraperResolver>();
        var priceLogService = scope.ServiceProvider.GetRequiredService<IPriceLogService>();
        var notificationLogService = scope.ServiceProvider.GetRequiredService<INotificationLogService>();
        var telegramService = scope.ServiceProvider.GetRequiredService<ITelegramService>();
        var userService = scope.ServiceProvider.GetRequiredService<IUserService>();
        var ruleService = scope.ServiceProvider.GetRequiredService<IProductRuleService>();
        var ruleResolver = scope.ServiceProvider.GetRequiredService<Business.Rules.IRuleStrategyResolver>();

        var allProducts = await productService.GetAllAsync();
        var activeProducts = allProducts.Where(p => p.IsActive).ToList();

        foreach (var product in activeProducts)
        {
            if (stoppingToken.IsCancellationRequested)
                break;

            try
            {
                var scraper = scraperResolver.Resolve(product.Platform);
                var currentScrapedPrice = await scraper.GetPriceAsync(product.ProductUrl);

                if (currentScrapedPrice != product.CurrentPrice)
                {
                    decimal oldPrice = product.CurrentPrice;
                    
                    // 1) Update Product (Veritabanındaki fiyat güncellenecek)
                    product.CurrentPrice = currentScrapedPrice;
                    product.LastCheckDate = DateTime.UtcNow;
                    await productService.UpdateAsync(product);

                    // 2) Log the price change (PriceLogs tablosuna kayıt)
                    await priceLogService.AddAsync(new PriceLog
                    {
                        ProductId = product.Id,
                        Price = currentScrapedPrice,
                        CreatedAt = DateTime.UtcNow
                    });

                    // 3) Rule Evaluation
                    var rules = await ruleService.GetAllByProductIdAsync(product.Id);
                    var activeRules = rules.Where(r => r.IsActive).ToList();

                    bool shouldNotify = false;

                    if (!activeRules.Any())
                    {
                        // Kural yoksa varsayılan olarak fiyat değiştiğinde her halükarda bildirim gönder
                        shouldNotify = true;
                    }
                    else
                    {
                        foreach (var rule in activeRules)
                        {
                            var strategy = ruleResolver.Resolve(rule.RuleType);
                            if (strategy.IsMatch(oldPrice, currentScrapedPrice, rule.Value))
                            {
                                shouldNotify = true;
                                break;
                            }
                        }
                    }

                    // 4) Send Notification if User has Telegram and a rule matched
                    var user = await userService.GetByIdAsync(product.UserId);
                    if (shouldNotify && user != null && user.TelegramChatId.HasValue)
                    {
                        string message = $"📉 *Fiyat Değişimi!*\n\n{product.ProductName} ürününde belirlediğiniz kurala göre fiyat değişikliği saptandı!\n\nEski Fiyat: {oldPrice:C}\nYeni Fiyat: {currentScrapedPrice:C}\n\nLink: {product.ProductUrl}";
                        
                        await telegramService.SendMessageAsync(user.TelegramChatId.Value, message);
                        
                        // 5) Log Notification
                        await notificationLogService.AddAsync(new NotificationLog
                        {
                            ProductId = product.Id,
                            OldPrice = oldPrice,
                            NewPrice = currentScrapedPrice,
                            SentAt = DateTime.UtcNow
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün ({ProductId}) fiyat kontrolünde hata oluştu. URL: {Url}", product.Id, product.ProductUrl);
            }

            // IP ban riskine karşı her ürün kontrolü sonrası bekleme
            await Task.Delay(1000, stoppingToken);
        }

        _logger.LogInformation("Fiyat taraması tamamlandı.");
    }
}
