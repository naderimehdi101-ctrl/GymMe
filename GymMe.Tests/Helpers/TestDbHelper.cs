namespace GymMe.Tests.Helpers;

public static class TestDbHelper
{
    public static async Task<(SqliteConnection Connection, AppDbContext Context)> CreateAppDbContextAsync()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();

        return (connection, context);
    }
}
