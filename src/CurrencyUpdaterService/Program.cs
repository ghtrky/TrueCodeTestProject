using CurrencyUpdaterService;
using Data;
using Data.DbRepositories;
using Data.DbRepositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text;

var builder = Host.CreateApplicationBuilder(args);

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<ICurrencyRepository, CurrencyRepository>();

builder.Services.AddHttpClient<CurrencyUpdaterWorker>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddHostedService<CurrencyUpdaterWorker>();

var host = builder.Build();
await host.RunAsync();
