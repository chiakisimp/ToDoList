using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoList.Core.Models;

public partial class TaskItem : ObservableObject
{
    public int Id { get; set; }

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private bool isCompleted;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public ObservableCollection<SubTask> SubTasks { get; set; } = new();

    [NotMapped]
    [ObservableProperty]
    private string newSubTaskTitle = string.Empty;
}
