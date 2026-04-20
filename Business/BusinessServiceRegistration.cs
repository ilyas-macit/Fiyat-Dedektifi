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
        services.AddScoped<IUserService, UserManager>();
        services.AddScoped<IProductService, ProductManager>();
        services.AddScoped<IPriceLogService, PriceLogManager>();
        services.AddScoped<INotificationLogService, NotificationLogManager>();
        
        services.AddScoped<IAuthService, AuthManager>();
        services.AddScoped<Core.Security.Jwt.ITokenHelper, Core.Security.Jwt.JwtHelper>();

        services.AddScoped<IScraperService, TrendyolScraper>();
        services.AddScoped<IScraperService, AmazonScraper>();
        services.AddScoped<IScraperService, HepsiburadaScraper>();
        services.AddScoped<IScraperResolver, ScraperResolver>();
        
        return services;
    }
}
