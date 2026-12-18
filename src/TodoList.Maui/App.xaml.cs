using Microsoft.EntityFrameworkCore;
using TodoList.Core.Data;
using TodoList.Core.ViewModels;

namespace TodoList.MauiClient;

public partial class App : Application
{
    public App(IDbContextFactory<AppDbContext> dbFactory, MainViewModel mainViewModel)
    {
        InitializeComponent();

        // Create the local SQLite database and seed categories on the first launch.
        using var db = dbFactory.CreateDbContext();
        db.Database.EnsureCreated();

        MainPage = new MainPage(mainViewModel);
    }
}
