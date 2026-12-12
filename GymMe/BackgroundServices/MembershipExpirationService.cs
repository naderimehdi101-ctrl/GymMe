
namespace GymMe.BackgroundServices;

public class MembershipExpirationService(
    IServiceScopeFactory scopeFactory,
    ILogger<MembershipExpirationService> logger) : BackgroundService
{
    private readonly TimeSpan _interval = TimeSpan.FromHours(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("MembershipExpirationService started.");

        using var timer = new PeriodicTimer(_interval);

        try
        {
            // Runs immediately on startup, then waits for each hourly tick
            do
            {
                await ExpireMembershipsAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("MembershipExpirationService is stopping.");
        }
    }

    private async Task ExpireMembershipsAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var now = DateOnly.FromDateTime(DateTime.UtcNow);

            var expiredCount = await dbContext.Memberships
                .Where(m => m.Status == MembershipStatus.Active && m.EndDate < now)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(m => m.Status, MembershipStatus.Expired),
                    stoppingToken);

            if (expiredCount > 0)
            {
                logger.LogInformation("Expired {Count} memberships.", expiredCount);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "An error occurred while expiring memberships.");
        }
    }
}
