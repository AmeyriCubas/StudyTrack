using Microsoft.EntityFrameworkCore;
using StudyTrack.Application.Common;
using StudyTrack.Application.Interfaces;
using StudyTrack.Domain.Enums;

namespace StudyTrack.Application.Features.Tasks.UpdateTaskStatus;

public sealed record UpdateTaskStatusCommand(
    Guid TaskId,
    TaskItemStatus Status);

public sealed class UpdateTaskStatusHandler
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UpdateTaskStatusHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<TaskResponse>> HandleAsync(
        UpdateTaskStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        if (_currentUser.StudentId is not Guid studentId)
        {
            return Result<TaskResponse>.Failure(
                "Authentication is required.",
                ErrorType.Unauthorized);
        }

        if (!Enum.IsDefined(command.Status))
        {
            return Result<TaskResponse>.Failure(
                "Invalid task status.",
                ErrorType.Validation);
        }

        var task = await _context.Tasks
            .Include(t => t.Subject)
            .FirstOrDefaultAsync(
                t => t.Id == command.TaskId && t.Subject.StudentId == studentId,
                cancellationToken);

        if (task is null)
        {
            return Result<TaskResponse>.Failure(
                "Task not found.",
                ErrorType.NotFound);
        }

        task.Status = command.Status;
        task.CompletedAtUtc = command.Status == TaskItemStatus.Completed
            ? DateTime.UtcNow
            : null;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<TaskResponse>.Success(new TaskResponse(
            task.Id,
            task.SubjectId,
            task.Subject.Name,
            task.Title,
            task.Description,
            task.DueDateUtc,
            task.Status,
            task.CreatedAtUtc,
            task.CompletedAtUtc));
    }
}
