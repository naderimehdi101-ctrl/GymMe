namespace GymMe.BackgroundServices;

public class IdempotencyCleanupService(
    IServiceScopeFactory scopeFactory,
    ILogger<IdempotencyCleanupService> logger) : BackgroundService
{
    private readonly TimeSpan _interval = TimeSpan.FromHours(1);
    private readonly TimeSpan _retentionPeriod = TimeSpan.FromHours(24);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("IdempotencyCleanupService started.");

        using var timer = new PeriodicTimer(_interval);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await CleanupExpiredRecordsAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("IdempotencyCleanupService is stopping.");
        }
    }

    private async Task CleanupExpiredRecordsAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var cutoff = DateTime.UtcNow - _retentionPeriod;

            var deletedCount = await dbContext.IdempotencyRecords
                .Where(r => r.CreatedAt < cutoff)
                .ExecuteDeleteAsync(stoppingToken);

            if (deletedCount > 0)
            {
                logger.LogInformation("Deleted {Count} expired idempotency records.", deletedCount);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "An error occurred while cleaning up idempotency records.");
        }
    }
}


