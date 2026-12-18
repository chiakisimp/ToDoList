using Microsoft.EntityFrameworkCore;
using TodoList.Core.Models;

namespace TodoList.Core.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<SubTask> SubTasks => Set<SubTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>()
            .HasMany(c => c.Tasks)
            .WithOne(t => t.Category)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<TaskItem>()
            .HasMany(t => t.SubTasks)
            .WithOne(s => s.TaskItem)
            .HasForeignKey(s => s.TaskItemId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Личное", ColorHex = "#64748B" },
            new Category { Id = 2, Name = "Работа", ColorHex = "#2563EB" },
            new Category { Id = 3, Name = "Учёба", ColorHex = "#7C3AED" },
            new Category { Id = 4, Name = "Покупки", ColorHex = "#059669" });
    }
}
