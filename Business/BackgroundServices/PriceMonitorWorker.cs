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

        var activeProducts = await productService.GetActiveProductsWithSourcesAsync();
        foreach (var product in activeProducts)
        {
            if (stoppingToken.IsCancellationRequested)
                break;

            try
            {
                if (product.Sources == null || !product.Sources.Any())
                    continue;

                decimal minPrice = decimal.MaxValue; 
                decimal maxPrice = decimal.MinValue;  

                foreach (var source in product.Sources)
                {
                    var scraper = scraperResolver.Resolve(source.Platform);
                    var currentScrapedPrice = await scraper.GetPriceAsync(source.ProductUrl);
                    
                    if (currentScrapedPrice > 0 && currentScrapedPrice < minPrice) minPrice = currentScrapedPrice; 
                    if (currentScrapedPrice > maxPrice) maxPrice = currentScrapedPrice;
                    
                    if (source.LastScrapedPrice == null || currentScrapedPrice != source.LastScrapedPrice)
                    {
                        source.LastScrapedPrice = currentScrapedPrice;
                        source.LastCheckDate = DateTime.UtcNow;

                        // Log the price change per source
                        await priceLogService.AddAsync(new PriceLog
                        {
                            ProductSourceId = source.Id,
                            Price = currentScrapedPrice,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                    
                    // IP ban riskine karşı her kaynak kontrolü sonrası bekleme
                    await Task.Delay(1000, stoppingToken);
                }

                if (minPrice != decimal.MaxValue)
                {
                    if (product.LastSourcePrice != minPrice)
                    {
                        // Rule Evaluation
                        var rules = await ruleService.GetAllByProductIdAsync(product.Id);
                        var activeRules = rules.Where(r => r.IsActive).ToList();

                        bool shouldNotify = false;

                        if (!activeRules.Any())
                        {
                            shouldNotify = true;
                        }
                        else
                        {
                            foreach (var rule in activeRules)
                            {
                                var strategy = ruleResolver.Resolve(rule.RuleType);
                                if (strategy.IsMatch(product.LastSourcePrice, minPrice, rule.Value))
                                {
                                    shouldNotify = true;
                                    break;
                                }
                            }
                        }

                        // Send Notification if User has Telegram and a rule matched
                        var user = await userService.GetByIdAsync(product.UserId);
                        if (shouldNotify && user != null && user.TelegramChatId.HasValue)
                        {
                            string message = $"📉 *Fiyat Değişimi!*\n\n{product.ProductName} ürününde belirlediğiniz kurala göre fiyat değişikliği saptandı!\n\nEski Fiyat: {product.LastSourcePrice:C}\n Yeni Fiyat: {minPrice:C}";
                            
                            await telegramService.SendMessageAsync(user.TelegramChatId.Value, message);
                            
                            await notificationLogService.AddAsync(new NotificationLog
                            {
                                ProductId = product.Id,
                                OldPrice = product.LastSourcePrice,
                                NewPrice = minPrice,
                                SentAt = DateTime.UtcNow
                            });
                        }

                        // Güncel fiyatı kaydet
                        product.LastSourcePrice = minPrice;
                        
                        await productService.UpdateAsync(product);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün ({ProductId}) kaynak fiyat kontrolünde hata oluştu.", product.Id);
            }
        }

        _logger.LogInformation("Fiyat taraması tamamlandı.");
    }
}
