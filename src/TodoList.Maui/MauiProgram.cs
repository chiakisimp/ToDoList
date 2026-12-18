using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TodoList.Core.Data;
using TodoList.Core.Services;
using TodoList.Core.ViewModels;

namespace TodoList.MauiClient;

public static class MauiProgram
{
    public static Microsoft.Maui.Hosting.MauiApp CreateMauiApp()
    {
        var builder = Microsoft.Maui.Hosting.MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => { });

        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "todolist.db3");
        builder.Services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlite($"Data Source={databasePath}"));

        builder.Services.AddSingleton<ITaskService, TaskService>();
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<MainPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
