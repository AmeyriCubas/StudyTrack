using Microsoft.EntityFrameworkCore;
using StudyTrack.Application.Common;
using StudyTrack.Application.Interfaces;

namespace StudyTrack.Application.Features.Tasks.UpdateTask;

public sealed record UpdateTaskCommand(
    Guid TaskId,
    Guid SubjectId,
    string Title,
    string? Description,
    DateTime DueDate);

public sealed class UpdateTaskHandler
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UpdateTaskHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<TaskResponse>> HandleAsync(
        UpdateTaskCommand command,
        CancellationToken cancellationToken = default)
    {
        if (_currentUser.StudentId is not Guid studentId)
        {
            return Result<TaskResponse>.Failure(
                "Authentication is required.",
                ErrorType.Unauthorized);
        }

        var validation = TaskInputValidator.ValidateAndNormalize(
            command.SubjectId,
            command.Title,
            command.Description,
            command.DueDate);

        if (!validation.IsSuccess)
        {
            return Result<TaskResponse>.Failure(
                validation.ErrorMessage!,
                validation.ErrorType!.Value);
        }

        var task = await _context.Tasks
            .FirstOrDefaultAsync(
                t => t.Id == command.TaskId && t.Subject.StudentId == studentId,
                cancellationToken);

        if (task is null)
        {
            return Result<TaskResponse>.Failure(
                "Task not found.",
                ErrorType.NotFound);
        }

        var targetSubject = await _context.Subjects
            .AsNoTracking()
            .Where(s => s.Id == command.SubjectId && s.StudentId == studentId)
            .Select(s => new { s.Id, s.Name })
            .FirstOrDefaultAsync(cancellationToken);

        if (targetSubject is null)
        {
            return Result<TaskResponse>.Failure(
                "Subject not found.",
                ErrorType.NotFound);
        }

        var (title, description, dueDateUtc) = validation.Value;
        task.SubjectId = targetSubject.Id;
        task.Title = title;
        task.Description = description;
        task.DueDateUtc = dueDateUtc;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<TaskResponse>.Success(new TaskResponse(
            task.Id,
            task.SubjectId,
            targetSubject.Name,
            task.Title,
            task.Description,
            task.DueDateUtc,
            task.Status,
            task.CreatedAtUtc,
            task.CompletedAtUtc));
    }
}
