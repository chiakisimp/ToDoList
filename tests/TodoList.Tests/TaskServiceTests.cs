using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TodoList.Core.Data;
using TodoList.Core.Services;
using Xunit;

namespace TodoList.Tests;

public class TaskServiceTests : IAsyncLifetime
{
    private SqliteConnection _connection = null!;
    private IDbContextFactory<AppDbContext> _factory = null!;
    private TaskService _service = null!;

    public async Task InitializeAsync()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        await _connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _factory = new TestDbContextFactory(options);
        await using var db = await _factory.CreateDbContextAsync();
        await db.Database.EnsureCreatedAsync();
        _service = new TaskService(_factory);
    }

    public async Task DisposeAsync() => await _connection.DisposeAsync();

    [Fact]
    public async Task AddTaskAsync_SavesTrimmedTitle()
    {
        var task = await _service.AddTaskAsync("  Купить хлеб  ", 1);

        Assert.Equal("Купить хлеб", task.Title);
        var tasks = await _service.GetTasksAsync();
        Assert.Single(tasks);
        Assert.Equal("Купить хлеб", tasks[0].Title);
    }

    [Fact]
    public async Task AddTaskAsync_RejectsEmptyTitle()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.AddTaskAsync("   ", null));
    }

    [Fact]
    public async Task SetTaskCompletedAsync_UpdatesCompletionFlag()
    {
        var task = await _service.AddTaskAsync("Тестовая задача", null);

        await _service.SetTaskCompletedAsync(task.Id, true);

        var saved = Assert.Single(await _service.GetTasksAsync());
        Assert.True(saved.IsCompleted);
    }

    [Fact]
    public async Task DeleteTaskAsync_RemovesTaskAndItsSubTasks()
    {
        var task = await _service.AddTaskAsync("Родительская задача", null);
        await _service.AddSubTaskAsync(task.Id, "Подзадача");

        await _service.DeleteTaskAsync(task.Id);

        Assert.Empty(await _service.GetTasksAsync());
        await using var db = await _factory.CreateDbContextAsync();
        Assert.Empty(await db.SubTasks.ToListAsync());
    }

    [Fact]
    public async Task AddSubTaskAsync_AddsSubTaskToTask()
    {
        var task = await _service.AddTaskAsync("Подготовить отчёт", null);

        await _service.AddSubTaskAsync(task.Id, "Собрать данные");

        var saved = Assert.Single(await _service.GetTasksAsync());
        Assert.Single(saved.SubTasks);
        Assert.Equal("Собрать данные", saved.SubTasks.First().Title);
    }

    private sealed class TestDbContextFactory(DbContextOptions<AppDbContext> options)
        : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);
        public Task<AppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new AppDbContext(options));
    }
}
