using Business;
using DataAccess;
using DataAccess.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Workers;

var builder = Host.CreateApplicationBuilder(args);

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add explicit layer registrations
builder.Services.AddDataAccessServices();
builder.Services.AddBusinessServices();

// Configuration for Telegram
builder.Services.Configure<Business.Dtos.TelegramOptions>(builder.Configuration.GetSection("TelegramBot"));

// Register the worker
builder.Services.AddHostedService<PriceMonitorWorker>();

var host = builder.Build();
host.Run();
