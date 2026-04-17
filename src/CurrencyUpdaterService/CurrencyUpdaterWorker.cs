using Data.DbEntities;
using Data.DbRepositories.Interfaces;
using System.Globalization;
using System.Xml.Linq;

namespace CurrencyUpdaterService;

public class CurrencyUpdaterWorker(
    ILogger<CurrencyUpdaterWorker> logger,
    ICurrencyRepository currencyRepository,
    HttpClient httpClient) : BackgroundService
{
    private const string CbrUrl = "http://www.cbr.ru/scripts/XML_daily.asp";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Currency update service started.");

        // Update immediately on startup
        await UpdateCurrenciesAsync(stoppingToken);

        // Then update every 6 hours
        using var periodicTimer = new PeriodicTimer(TimeSpan.FromHours(6));
        while (await periodicTimer.WaitForNextTickAsync(stoppingToken))
        {
            await UpdateCurrenciesAsync(stoppingToken);
        }
    }

    private async Task UpdateCurrenciesAsync(CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Starting currency rates update from CBR...");

            var bytes = await httpClient.GetByteArrayAsync(CbrUrl, cancellationToken);

            // CBR returns XML in Windows-1251 encoding
            var encoding = System.Text.Encoding.GetEncoding("windows-1251");
            var xml = encoding.GetString(bytes);

            var doc = XDocument.Parse(xml);

            var currencies = doc.Descendants("Valute").Select(x => new Currency
            {
                ExternalId = x.Attribute("ID")?.Value ?? string.Empty,
                Name = x.Element("Name")?.Value ?? string.Empty,
                Rate = decimal.Parse(
                    x.Element("Value")?.Value?.Replace(",", ".") ?? "0",
                    CultureInfo.InvariantCulture)
            }).ToList();

            foreach (var currency in currencies)
            {
                await currencyRepository.UpsertAsync(currency, cancellationToken);
                logger.LogInformation(
                    "Currency updated: {ExternalId} - {Name} = {Rate} RUB",
                    currency.ExternalId,
                    currency.Name,
                    currency.Rate);
            }

            logger.LogInformation(
                "Currency update completed. Total updated: {Count}.",
                currencies.Count);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Error occurred while updating currency rates: {Message}",
                ex.Message);
        }
    }
}