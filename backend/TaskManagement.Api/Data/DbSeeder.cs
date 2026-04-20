using TaskManagement.Api.Models;

namespace TaskManagement.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Tasks.Any()) return;

        db.Tasks.AddRange(
            new TaskItem { Title = "Prepare onboarding checklist", Description = "Document first-week setup steps for new hires.", Status = Models.TaskStatus.New, CreatedAt = DateTime.UtcNow.AddDays(-3) },
            new TaskItem { Title = "Review pull request #42", Description = "Check the pagination refactor and leave feedback.", Status = Models.TaskStatus.InProgress, CreatedAt = DateTime.UtcNow.AddDays(-2) },
            new TaskItem { Title = "Ship release notes", Description = "Summarize changes included in the April release.", Status = Models.TaskStatus.Completed, CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new TaskItem { Title = "Plan sprint retrospective", Description = "Collect team feedback and prepare agenda.", Status = Models.TaskStatus.New, CreatedAt = DateTime.UtcNow.AddHours(-10) },
            new TaskItem { Title = "Update API documentation", Description = "Reflect the new task filtering query parameters.", Status = Models.TaskStatus.InProgress, CreatedAt = DateTime.UtcNow.AddHours(-5) }
        );

        db.SaveChanges();
    }
}
