using Entities.Concretes;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Contexts;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductSource> ProductSources { get; set; }
    public DbSet<PriceLog> PriceLogs { get; set; }
    public DbSet<NotificationLog> NotificationLogs { get; set; }
    public DbSet<ProductRule> ProductRules { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User Configurations
        modelBuilder.Entity<User>()
            .Property(u => u.Email)
            .HasMaxLength(255)
            .IsRequired();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Product Configurations
        modelBuilder.Entity<Product>()
            .Property(p => p.ProductName)
            .HasMaxLength(500)
            .IsRequired();

        modelBuilder.Entity<Product>()
            .Property(p => p.CurrentPrice)
            .HasColumnType("decimal(18,2)");

      

        // ProductSource Configurations
        modelBuilder.Entity<ProductSource>()
            .Property(p => p.Platform)
            .HasColumnType("smallint");

        modelBuilder.Entity<ProductSource>()
            .Property(p => p.ProductUrl)
            .HasMaxLength(1000)
            .IsRequired();

        modelBuilder.Entity<ProductSource>()
            .Property(p => p.LastScrapedPrice)
            .HasColumnType("decimal(18,2)");

        // PriceLog Configurations
        modelBuilder.Entity<PriceLog>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        // NotificationLog Configurations
        modelBuilder.Entity<NotificationLog>()
            .Property(n => n.OldPrice)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<NotificationLog>()
            .Property(n => n.NewPrice)
            .HasColumnType("decimal(18,2)");
            
        // ProductRule Configurations
        modelBuilder.Entity<ProductRule>()
            .Property(pr => pr.Value)
            .HasColumnType("decimal(18,2)");
            
        modelBuilder.Entity<ProductRule>()
            .Property(pr => pr.RuleType)
            .HasColumnType("smallint");
            
        // İlişkiler genellikle konvensiyon üzerinden otomatik ayarlanır, ancak özelleştirme yapılacaksa buraya eklenebilir.
    }
}
