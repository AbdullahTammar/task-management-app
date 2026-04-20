using TaskStatus = TaskManagement.Api.Models.TaskStatus;

namespace TaskManagement.Api.Features.Tasks;

public record TaskResponse(
    int Id,
    string Title,
    string? Description,
    TaskStatus Status,
    DateTime CreatedAt);

public record CreateTaskRequest(string Title, string? Description, TaskStatus Status);

public record UpdateTaskRequest(string Title, string? Description, TaskStatus Status);

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);
