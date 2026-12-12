using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;


namespace GymMe.Tests.BackgroundServices;

public class IdempotencyCleanUpServiceTests
{
    [Fact]
    public async Task CleanupExpiredRecordsAsync_DeletesOnlyExpiredRecords()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var services = new ServiceCollection();
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection));
        await using var serviceProvider = services.BuildServiceProvider();

        await using (var seedScope = serviceProvider.CreateAsyncScope())
        {
            var db = seedScope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.EnsureCreatedAsync();

            var now = DateTime.UtcNow;
            db.IdempotencyRecords.AddRange(
                new IdempotencyRecord
                {
                    Key = "expired-key",
                    UserId = 1,
                    CreatedAt = now.AddHours(-48),
                    ExpiresAt = now.AddHours(-24)
                },
                new IdempotencyRecord
                {
                    Key = "active-key",
                    UserId = 1,
                    CreatedAt = now,
                    ExpiresAt = now.AddHours(24)
                });
            await db.SaveChangesAsync();
        }

        var scopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();
        var service = new IdempotencyCleanupService(scopeFactory, NullLogger<IdempotencyCleanupService>.Instance);

        await service.CleanupExpiredRecordsAsync(CancellationToken.None);

        await using var assertScope = scopeFactory.CreateAsyncScope();
        var assertDb = assertScope.ServiceProvider.GetRequiredService<AppDbContext>();
        var remaining = await assertDb.IdempotencyRecords.ToListAsync();

        Assert.Single(remaining);
        Assert.Equal("active-key", remaining[0].Key);
    }
}