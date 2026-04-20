using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.Models;
using TaskStatus = TaskManagement.Api.Models.TaskStatus;

namespace TaskManagement.Api.Features.Tasks;

public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/tasks").WithTags("Tasks");

        group.MapGet("/", GetTasks);
        group.MapGet("/{id:int}", GetTaskById);
        group.MapPost("/", CreateTask);
        group.MapPut("/{id:int}", UpdateTask);
        group.MapDelete("/{id:int}", DeleteTask);

        return app;
    }

    private static async Task<IResult> GetTasks(
        AppDbContext db,
        string? search,
        TaskStatus? status,
        int page = 1,
        int pageSize = 10,
        CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var query = db.Tasks.AsNoTracking().AsQueryable();

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(t => t.Title.ToLower().Contains(term));
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TaskResponse(t.Id, t.Title, t.Description, t.Status, t.CreatedAt))
            .ToListAsync(ct);

        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        return Results.Ok(new PagedResult<TaskResponse>(items, total, page, pageSize, totalPages));
    }

    private static async Task<IResult> GetTaskById(int id, AppDbContext db, CancellationToken ct)
    {
        var task = await db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);
        return task is null
            ? Results.NotFound()
            : Results.Ok(new TaskResponse(task.Id, task.Title, task.Description, task.Status, task.CreatedAt));
    }

    private static async Task<IResult> CreateTask(
        CreateTaskRequest request,
        IValidator<CreateTaskRequest> validator,
        AppDbContext db,
        CancellationToken ct)
    {
        var result = await validator.ValidateAsync(request, ct);
        if (!result.IsValid)
            return Results.ValidationProblem(result.ToDictionary());

        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Status = request.Status,
            CreatedAt = DateTime.UtcNow
        };

        db.Tasks.Add(task);
        await db.SaveChangesAsync(ct);

        var response = new TaskResponse(task.Id, task.Title, task.Description, task.Status, task.CreatedAt);
        return Results.Created($"/tasks/{task.Id}", response);
    }

    private static async Task<IResult> UpdateTask(
        int id,
        UpdateTaskRequest request,
        IValidator<UpdateTaskRequest> validator,
        AppDbContext db,
        CancellationToken ct)
    {
        var result = await validator.ValidateAsync(request, ct);
        if (!result.IsValid)
            return Results.ValidationProblem(result.ToDictionary());

        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (task is null) return Results.NotFound();

        task.Title = request.Title.Trim();
        task.Description = request.Description?.Trim();
        task.Status = request.Status;

        await db.SaveChangesAsync(ct);

        return Results.Ok(new TaskResponse(task.Id, task.Title, task.Description, task.Status, task.CreatedAt));
    }

    private static async Task<IResult> DeleteTask(int id, AppDbContext db, CancellationToken ct)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (task is null) return Results.NotFound();

        db.Tasks.Remove(task);
        await db.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
