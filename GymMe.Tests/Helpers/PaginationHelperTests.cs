
namespace GymMe.Tests.Helpers;

public class PaginationHelperTests
{
    private sealed class TestEntity
    {
        public int Id { get; set; }
    }

    private sealed class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options)
    {
        public DbSet<TestEntity> Items => Set<TestEntity>();
    }

    private static async Task<(SqliteConnection Connection, TestDbContext Context)> CreateContextAsync(int itemCount = 0)
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new TestDbContext(options);
        await context.Database.EnsureCreatedAsync();

        if (itemCount > 0)
        {
            var items = Enumerable.Range(1, itemCount)
                .Select(id => new TestEntity { Id = id });
            await context.Items.AddRangeAsync(items);
            await context.SaveChangesAsync();
        }

        return (connection, context);
    }

    [Theory]
    [InlineData(-1, 10)]
    [InlineData(null, 0)]
    public async Task ToCursorPageAsync_InvalidArguments_ThrowsArgumentException(int? lastId, int pageSize)
    {
        var (connection, context) = await CreateContextAsync();
        await using var _ = context;
        await using var __ = connection;

        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            context.Items.ToCursorPageAsync(lastId, pageSize, x => x.Id));

        Assert.Equal("Last ID cannot be negative & Pagesize must be atleast 1", ex.Message);
    }

    [Fact]
    public async Task ToCursorPageAsync_MoreItemsThanPageSize_ReturnsPageAndNextCursor()
    {
        var (connection, context) = await CreateContextAsync(itemCount: 5);
        await using var _ = context;
        await using var __ = connection;

        var result = await context.Items.ToCursorPageAsync(lastId: null, pageSize: 2, x => x.Id);

        Assert.True(result.HasNextPage);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(2, result.NextCursor);
        Assert.Equal([1, 2], result.Items.Select(x => x.Id).ToArray());
    }

    [Fact]
    public async Task ToCursorPageAsync_ExactPageSize_ReturnsNoNextPage()
    {
        var (connection, context) = await CreateContextAsync(itemCount: 3);
        await using var _ = context;
        await using var __ = connection;

        var result = await context.Items.ToCursorPageAsync(lastId: null, pageSize: 3, x => x.Id);

        Assert.False(result.HasNextPage);
        Assert.Null(result.NextCursor);
        Assert.Equal(3, result.Items.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public async Task ToCursorPageAsync_FewerOrNoItemsThanPageSize_ReturnsNoNextPage(int itemCount)
    {
        var (connection, context) = await CreateContextAsync(itemCount);
        await using var _ = context;
        await using var __ = connection;

        var result = await context.Items.ToCursorPageAsync(lastId: null, pageSize: 5, x => x.Id);

        Assert.False(result.HasNextPage);
        Assert.Null(result.NextCursor);
        Assert.Equal(itemCount, result.Items.Count);
    }

    [Fact]
    public async Task ToCursorPageAsync_PageSizeExceedsMax_CapsItemsToMaxPageSize()
    {
        var (connection, context) = await CreateContextAsync(itemCount: 25);
        await using var _ = context;
        await using var __ = connection;

        var result = await context.Items.ToCursorPageAsync(
            lastId: null,
            pageSize: PaginationHelper.maxPageSize + 10,
            x => x.Id);

        Assert.True(result.HasNextPage);
        Assert.Equal(PaginationHelper.maxPageSize, result.Items.Count);
        Assert.Equal(PaginationHelper.maxPageSize, result.NextCursor);
    }
}
