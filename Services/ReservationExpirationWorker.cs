
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Tazkara.Services;

public class ReservationExpirationWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    private readonly ILogger<ReservationExpirationWorker> _logger;

    private static readonly TimeSpan CheckInterval =
        TimeSpan.FromSeconds(30);

    public ReservationExpirationWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<ReservationExpirationWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "[TAZKARA] Reservation expiration worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope =
                    _scopeFactory.CreateAsyncScope();

                var expirationService =
                    scope.ServiceProvider
                        .GetRequiredService<ReservationExpirationService>();

                int expiredCount =
                    await expirationService
                        .ExpireReservationsAsync(stoppingToken);

                if (expiredCount > 0)
                {
                    _logger.LogInformation(
                        "[TAZKARA] {Count} reservation(s) expired. Stock released.",
                        expiredCount);
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "[TAZKARA] Reservation expiration failed. Retrying on next cycle.");
            }

            try
            {
                await Task.Delay(
                    CheckInterval,
                    stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation(
            "[TAZKARA] Reservation expiration worker stopped.");
    }
}
