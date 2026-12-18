using CommunityToolkit.Mvvm.ComponentModel;

namespace TodoList.Core.Models;

public partial class SubTask : ObservableObject
{
    public int Id { get; set; }

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private bool isCompleted;

    public int TaskItemId { get; set; }
    public TaskItem? TaskItem { get; set; }
}
