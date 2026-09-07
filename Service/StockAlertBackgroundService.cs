using Eletronic_Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Eletronic_Api.Service;

public sealed class StockAlertBackgroundService : BackgroundService
{
    private const decimal LowStockThreshold = 10;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<StockAlertBackgroundService> _logger;
    private readonly Dictionary<int, string> _lastStatus = new();

    public StockAlertBackgroundService(IServiceScopeFactory scopeFactory, ILogger<StockAlertBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<APIContext>();
                var telegram = scope.ServiceProvider.GetRequiredService<ITelegramNotificationService>();
                // An out-of-stock product always needs attention, even if it was marked
                // inactive. Low-stock reminders are only relevant for active products.
                var products = await db.Products
                    .Where(p => p.StockQuantity <= 0 || (p.IsActive && p.StockQuantity <= LowStockThreshold))
                    .Select(p => new { p.ProductID, p.ProductName, p.StockQuantity, p.StockUnit }).ToListAsync(stoppingToken);

                foreach (var product in products)
                {
                    var status = product.StockQuantity <= 0 ? "out" : "low";
                    if (!_lastStatus.TryGetValue(product.ProductID, out var previous) || previous != status)
                    {
                        var sent = await telegram.SendStockAlertAsync(product.ProductName ?? "Unknown product", product.StockQuantity, product.StockUnit);
                        if (sent)
                            _lastStatus[product.ProductID] = status;
                    }
                }
                foreach (var id in _lastStatus.Keys.Except(products.Select(p => p.ProductID)).ToList()) _lastStatus.Remove(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Stock alert polling failed");
            }
            try
            {
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // Normal shutdown; do not report it as a polling failure.
            }
        }
    }
}
