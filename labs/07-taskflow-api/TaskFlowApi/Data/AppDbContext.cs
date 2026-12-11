using Microsoft.EntityFrameworkCore;
using TaskFlowApi.Entities;
using TaskFlowApi.Exceptions;

namespace TaskFlowApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Project>(e =>
        {
            e.Property(p => p.Name).IsRequired().HasMaxLength(100);
            // Project -> TaskItem (1:M), каскадное удаление
            e.HasMany(p => p.Tasks).WithOne(t => t.Project)
                .HasForeignKey(t => t.ProjectId).OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<TaskItem>(e =>
        {
            e.Property(t => t.Title).IsRequired().HasMaxLength(200);
            e.HasIndex(t => t.Status); // быстрый фильтр по статусу
            // AppUser -> TaskItem (1:M)
            e.HasOne(t => t.AssignedTo).WithMany(u => u.AssignedTasks)
                .HasForeignKey(t => t.AssignedToId).OnDelete(DeleteBehavior.SetNull);
            // TaskItem -> Comment (1:M), каскадное удаление
            e.HasMany(t => t.Comments).WithOne(c => c.TaskItem)
                .HasForeignKey(c => c.TaskItemId).OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<Comment>(e =>
        {
            e.Property(c => c.Content).IsRequired().HasMaxLength(500);
            // AppUser -> Comment (1:M)
            e.HasOne(c => c.Author).WithMany(u => u.Comments)
                .HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<IdempotencyRecord>(e =>
        {
            e.HasKey(r => r.Key);
            e.Property(r => r.Key).HasMaxLength(64);
        });

        // Seed data
        var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        mb.Entity<AppUser>().HasData(new AppUser
        {
            Id = 1, Username = "admin", Email = "admin@taskflow.local", PasswordHash = "seed-not-a-real-hash"
        });
        mb.Entity<Project>().HasData(new Project
        {
            Id = 1, Name = "Seed-проект", Description = "Создан при первом запуске", CreatedAt = seedDate
        });
        mb.Entity<TaskItem>().HasData(new TaskItem
        {
            Id = 1, ProjectId = 1, Title = "Сверстать главную", Description = "Seed-задача",
            Status = TaskItemStatus.ToDo, Priority = TaskPriority.Medium, AssignedToId = 1,
            DueDate = new DateTime(2035, 1, 1, 0, 0, 0, DateTimeKind.Utc), CreatedAt = seedDate
        });
    }
}

public static class AppDbContextExtensions
{
    /// <summary>Проверяет существование проекта и (опционально) исполнителя, иначе бросает NotFoundException.</summary>
    public static async Task EnsureProjectAndAssigneeAsync(this AppDbContext db, int projectId, int? assignedToId)
    {
        if (!await db.Projects.AnyAsync(p => p.Id == projectId))
            throw new NotFoundException($"Проект с id={projectId} не найден");
        if (assignedToId.HasValue && !await db.Users.AnyAsync(u => u.Id == assignedToId.Value))
            throw new NotFoundException($"Пользователь с id={assignedToId} не найден");
    }
}
