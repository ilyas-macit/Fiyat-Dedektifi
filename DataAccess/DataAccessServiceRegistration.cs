using DataAccess.Abstracts;
using DataAccess.Concretes;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccess;

public static class DataAccessServiceRegistration
{
    public static IServiceCollection AddDataAccessServices(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductRuleRepository, ProductRuleRepository>();
        services.AddScoped<IPriceLogRepository, PriceLogRepository>();
        services.AddScoped<IProductSourceRepository, ProductSourceRepository>();
        services.AddScoped<INotificationLogRepository, NotificationLogRepository>();
        
        return services;
    }
}
