using System.Collections.ObjectModel;

namespace TodoList.Core.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#64748B";
    public ICollection<TaskItem> Tasks { get; set; } = new ObservableCollection<TaskItem>();
}
