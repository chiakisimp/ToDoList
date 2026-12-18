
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
        _connection = new SqliteConnection(
            "Data Source=:memory:;Foreign Keys=True");

        await _connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _factory = new TestDbContextFactory(options);

        await using var db = await _factory.CreateDbContextAsync();
        await db.Database.EnsureCreatedAsync();

        _service = new TaskService(_factory);
    }

    public async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
    }

    // Проверка получения категорий
    [Fact]
    public async Task GetCategoriesAsync_ReturnsFourSeededCategories()
    {
        var categories = await _service.GetCategoriesAsync();

        Assert.Equal(4, categories.Count);

        Assert.Contains(categories, c => c.Name == "Личное");
        Assert.Contains(categories, c => c.Name == "Работа");
        Assert.Contains(categories, c => c.Name == "Учёба");
        Assert.Contains(categories, c => c.Name == "Покупки");
    }

    // Добавление задачи
    [Fact]
    public async Task AddTaskAsync_SavesTrimmedTitleAndCategory()
    {
        const int categoryId = 1;

        var task = await _service.AddTaskAsync(
            "  Тестовая задача  ", categoryId);

        Assert.Equal("Тестовая задача", task.Title);
        Assert.Equal(categoryId, task.CategoryId);

        var saved = Assert.Single(await _service.GetTasksAsync());

        Assert.Equal("Тестовая задача", saved.Title);
        Assert.Equal(categoryId, saved.CategoryId);
    }

    // Проверка запрета пустого названия задачи
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddTaskAsync_RejectsEmptyTitle(string title)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddTaskAsync(title, null));
    }

    // Отметка задачи как выполненной
    [Fact]
    public async Task SetTaskCompletedAsync_UpdatesCompletionFlag()
    {
        var task = await CreateTaskAsync();

        await _service.SetTaskCompletedAsync(task.Id, true);

        var saved = Assert.Single(await _service.GetTasksAsync());

        Assert.True(saved.IsCompleted);
    }

    // Удаление задачи
    [Fact]
    public async Task DeleteTaskAsync_RemovesTask()
    {
        var task = await CreateTaskAsync();

        await _service.DeleteTaskAsync(task.Id);

        Assert.Empty(await _service.GetTasksAsync());
    }

    // Добавление подзадачи
    [Fact]
    public async Task AddSubTaskAsync_AddsSubTaskToTask()
    {
        var task = await CreateTaskAsync();

        var subTask = await _service.AddSubTaskAsync(
            task.Id, "  Тестовая подзадача  ");

        Assert.Equal("Тестовая подзадача", subTask.Title);
        Assert.Equal(task.Id, subTask.TaskItemId);

        var savedTask = Assert.Single(await _service.GetTasksAsync());
        var savedSubTask = Assert.Single(savedTask.SubTasks);

        Assert.Equal("Тестовая подзадача", savedSubTask.Title);
    }

    // Проверка запрета пустого названия подзадачи
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddSubTaskAsync_RejectsEmptyTitle(string title)
    {
        var task = await CreateTaskAsync();

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.AddSubTaskAsync(task.Id, title));
    }

    // Добавление подзадачи к несуществующей задаче
    [Fact]
    public async Task AddSubTaskAsync_RejectsUnknownTask()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.AddSubTaskAsync(999, "Подзадача"));
    }

    // Отметка подзадачи как выполненной
    [Fact]
    public async Task SetSubTaskCompletedAsync_UpdatesCompletionFlag()
    {
        var task = await CreateTaskAsync();

        var subTask = await _service.AddSubTaskAsync(
            task.Id, "Подзадача");

        await _service.SetSubTaskCompletedAsync(subTask.Id, true);

        var savedTask = Assert.Single(await _service.GetTasksAsync());
        var savedSubTask = Assert.Single(savedTask.SubTasks);

        Assert.True(savedSubTask.IsCompleted);
    }

    // Удаление подзадачи
    [Fact]
    public async Task DeleteSubTaskAsync_RemovesSubTask()
    {
        var task = await CreateTaskAsync();

        var subTask = await _service.AddSubTaskAsync(
            task.Id, "Подзадача");

        await _service.DeleteSubTaskAsync(subTask.Id);

        var savedTask = Assert.Single(await _service.GetTasksAsync());

        Assert.Empty(savedTask.SubTasks);
    }

    // Каскадное удаление подзадач при удалении задачи
    [Fact]
    public async Task DeleteTaskAsync_AlsoDeletesAllSubTasks()
    {
        var task = await CreateTaskAsync();

        await _service.AddSubTaskAsync(task.Id, "Первая подзадача");
        await _service.AddSubTaskAsync(task.Id, "Вторая подзадача");

        await _service.DeleteTaskAsync(task.Id);

        Assert.Empty(await _service.GetTasksAsync());

        await using var db = await _factory.CreateDbContextAsync();

        Assert.Empty(await db.SubTasks.ToListAsync());
    }

    // Вспомогательный метод создания задачи
    private Task<TodoList.Core.Models.TaskItem> CreateTaskAsync()
    {
        return _service.AddTaskAsync("Тестовая задача", 1);
    }

    // Фабрика контекста базы данных для тестов
    private sealed class TestDbContextFactory(
        DbContextOptions<AppDbContext> options)
        : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext()
        {
            return new AppDbContext(options);
        }

        public Task<AppDbContext> CreateDbContextAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new AppDbContext(options));
        }
    }
}
