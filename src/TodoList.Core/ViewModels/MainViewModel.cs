using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TodoList.Core.Models;
using TodoList.Core.Services;

namespace TodoList.Core.ViewModels;

public partial class MainViewModel(ITaskService taskService) : ObservableObject
{
    public ObservableCollection<TaskItem> Tasks { get; } = [];
    public ObservableCollection<Category> Categories { get; } = [];

    [ObservableProperty]
    private string newTaskTitle = string.Empty;

    [ObservableProperty]
    private Category? selectedCategory;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            Categories.Clear();
            foreach (var category in await taskService.GetCategoriesAsync())
                Categories.Add(category);

            Tasks.Clear();
            foreach (var task in await taskService.GetTasksAsync())
                Tasks.Add(task);

            if (SelectedCategory is null && Categories.Count > 0)
                SelectedCategory = Categories[0];
        }
        catch (Exception ex)
        {
            StatusMessage = $"Не удалось загрузить данные: {ex.Message}";
        }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task AddTaskAsync()
    {
        if (string.IsNullOrWhiteSpace(NewTaskTitle)) return;
        try
        {
            var task = await taskService.AddTaskAsync(NewTaskTitle, SelectedCategory?.Id);
            var all = await taskService.GetTasksAsync();
            var saved = all.First(t => t.Id == task.Id);
            Tasks.Insert(0, saved);
            NewTaskTitle = string.Empty;
            StatusMessage = "Задача добавлена.";
        }
        catch (Exception ex) { StatusMessage = ex.Message; }
    }

    [RelayCommand]
    private async Task ToggleTaskAsync(TaskItem? task)
    {
        if (task is null) return;
        try
        {
            await taskService.SetTaskCompletedAsync(task.Id, task.IsCompleted);
            SortTasks();
        }
        catch (Exception ex) { StatusMessage = ex.Message; }
    }

    [RelayCommand]
    private async Task DeleteTaskAsync(TaskItem? task)
    {
        if (task is null) return;
        await taskService.DeleteTaskAsync(task.Id);
        Tasks.Remove(task);
        StatusMessage = "Задача удалена.";
    }

    [RelayCommand]
    private async Task AddSubTaskAsync(TaskItem? task)
    {
        if (task is null || string.IsNullOrWhiteSpace(task.NewSubTaskTitle)) return;
        try
        {
            var sub = await taskService.AddSubTaskAsync(task.Id, task.NewSubTaskTitle);
            task.SubTasks.Add(sub);
            task.NewSubTaskTitle = string.Empty;
        }
        catch (Exception ex) { StatusMessage = ex.Message; }
    }

    [RelayCommand]
    private async Task ToggleSubTaskAsync(SubTask? subTask)
    {
        if (subTask is null) return;
        await taskService.SetSubTaskCompletedAsync(subTask.Id, subTask.IsCompleted);
    }

    [RelayCommand]
    private async Task DeleteSubTaskAsync(SubTask? subTask)
    {
        if (subTask is null) return;
        await taskService.DeleteSubTaskAsync(subTask.Id);
        foreach (var task in Tasks)
            if (task.SubTasks.Contains(subTask))
            {
                task.SubTasks.Remove(subTask);
                break;
            }
    }

    private void SortTasks()
    {
        var ordered = Tasks.OrderBy(t => t.IsCompleted).ThenByDescending(t => t.CreatedAt).ToList();
        Tasks.Clear();
        foreach (var task in ordered) Tasks.Add(task);
    }
}
