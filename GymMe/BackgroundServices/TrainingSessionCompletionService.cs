
namespace GymMe.BackgroundServices;

public class TrainingSessionCompletionService(
    IServiceScopeFactory scopeFactory,
    ILogger<TrainingSessionCompletionService> logger) : BackgroundService
{
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(15);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        logger.LogInformation("TrainingSessionCompletionService started.");

        using var timer = new PeriodicTimer(_interval);

        try
        {
            do
            {
                await CompletePastSessionsAsync(ct);
            }
            while (await timer.WaitForNextTickAsync(ct));
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("TrainingSessionCompletionService is stopping.");
        }
    }

    private async Task CompletePastSessionsAsync(CancellationToken ct)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var now = DateTime.UtcNow;

            var completedCount = await dbContext.TrainingSessions
                .Where(x => x.Status == Status.Scheduled && x.EndTime < now)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(x => x.Status, Status.Completed),
                    ct);

            if (completedCount > 0)
            {
                logger.LogInformation("Marked {Count} training sessions as completed.", completedCount);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "An error occurred while updating training sessions.");
        }
    }
}
