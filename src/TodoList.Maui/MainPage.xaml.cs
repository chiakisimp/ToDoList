using TodoList.Core.Models;
using TodoList.Core.ViewModels;

namespace TodoList.MauiClient;

public partial class MainPage : ContentPage
{
    private MainViewModel ViewModel => (MainViewModel)BindingContext;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ViewModel.LoadCommand.ExecuteAsync(null);
    }

    private async void OnTaskCheckedChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox checkBox && checkBox.BindingContext is TaskItem task)
        {
            task.IsCompleted = e.Value;
            await ViewModel.ToggleTaskCommand.ExecuteAsync(task);
        }
    }

    private async void OnSubTaskCheckedChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox checkBox && checkBox.BindingContext is SubTask subTask)
        {
            subTask.IsCompleted = e.Value;
            await ViewModel.ToggleSubTaskCommand.ExecuteAsync(subTask);
        }
    }

    private async void OnAddSubTaskClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is TaskItem task)
            await ViewModel.AddSubTaskCommand.ExecuteAsync(task);
    }

    private async void OnDeleteSubTaskClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is SubTask subTask)
            await ViewModel.DeleteSubTaskCommand.ExecuteAsync(subTask);
    }
}
