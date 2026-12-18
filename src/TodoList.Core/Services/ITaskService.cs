using TodoList.Core.Models;

namespace TodoList.Core.Services;

public interface ITaskService
{
    Task<IReadOnlyList<TaskItem>> GetTasksAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<TaskItem> AddTaskAsync(string title, int? categoryId, CancellationToken cancellationToken = default);
    Task SetTaskCompletedAsync(int taskId, bool isCompleted, CancellationToken cancellationToken = default);
    Task DeleteTaskAsync(int taskId, CancellationToken cancellationToken = default);
    Task<SubTask> AddSubTaskAsync(int taskId, string title, CancellationToken cancellationToken = default);
    Task SetSubTaskCompletedAsync(int subTaskId, bool isCompleted, CancellationToken cancellationToken = default);
    Task DeleteSubTaskAsync(int subTaskId, CancellationToken cancellationToken = default);
}
