using Microsoft.EntityFrameworkCore;
using TodoList.Core.Data;
using TodoList.Core.Models;

namespace TodoList.Core.Services;

public class TaskService(IDbContextFactory<AppDbContext> contextFactory) : ITaskService
{
    public async Task<IReadOnlyList<TaskItem>> GetTasksAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.Tasks
            .Include(t => t.Category)
            .Include(t => t.SubTasks)
            .OrderBy(t => t.IsCompleted)
            .ThenByDescending(t => t.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(cancellationToken);
    }

    public async Task<TaskItem> AddTaskAsync(string title, int? categoryId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Название задачи не может быть пустым.", nameof(title));

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var task = new TaskItem
        {
            Title = title.Trim(),
            CategoryId = categoryId,
            CreatedAt = DateTime.Now
        };
        db.Tasks.Add(task);
        await db.SaveChangesAsync(cancellationToken);
        return task;
    }

    public async Task SetTaskCompletedAsync(int taskId, bool isCompleted, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var task = await db.Tasks.FindAsync([taskId], cancellationToken)
            ?? throw new KeyNotFoundException($"Задача {taskId} не найдена.");
        task.IsCompleted = isCompleted;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteTaskAsync(int taskId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var task = await db.Tasks.FindAsync([taskId], cancellationToken);
        if (task is null) return;
        db.Tasks.Remove(task);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<SubTask> AddSubTaskAsync(int taskId, string title, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Название подзадачи не может быть пустым.", nameof(title));

        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        if (!await db.Tasks.AnyAsync(t => t.Id == taskId, cancellationToken))
            throw new KeyNotFoundException($"Задача {taskId} не найдена.");

        var subTask = new SubTask { TaskItemId = taskId, Title = title.Trim() };
        db.SubTasks.Add(subTask);
        await db.SaveChangesAsync(cancellationToken);
        return subTask;
    }

    public async Task SetSubTaskCompletedAsync(int subTaskId, bool isCompleted, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var subTask = await db.SubTasks.FindAsync([subTaskId], cancellationToken)
            ?? throw new KeyNotFoundException($"Подзадача {subTaskId} не найдена.");
        subTask.IsCompleted = isCompleted;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteSubTaskAsync(int subTaskId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var subTask = await db.SubTasks.FindAsync([subTaskId], cancellationToken);
        if (subTask is null) return;
        db.SubTasks.Remove(subTask);
        await db.SaveChangesAsync(cancellationToken);
    }
}
