using Microsoft.EntityFrameworkCore;
using StudyTrack.Application.Common;
using StudyTrack.Application.Interfaces;
using StudyTrack.Domain.Entities;
using StudyTrack.Domain.Enums;

namespace StudyTrack.Application.Features.Tasks.CreateTask;

public sealed record CreateTaskCommand(
    Guid SubjectId,
    string Title,
    string? Description,
    DateTime DueDate);

public sealed class CreateTaskHandler
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateTaskHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<TaskResponse>> HandleAsync(
        CreateTaskCommand command,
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

        var subject = await _context.Subjects
            .AsNoTracking()
            .Where(s => s.Id == command.SubjectId && s.StudentId == studentId)
            .Select(s => new { s.Id, s.Name })
            .FirstOrDefaultAsync(cancellationToken);

        if (subject is null)
        {
            return Result<TaskResponse>.Failure(
                "Subject not found.",
                ErrorType.NotFound);
        }

        var (title, description, dueDateUtc) = validation.Value;

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            SubjectId = subject.Id,
            Title = title,
            Description = description,
            DueDateUtc = dueDateUtc,
            Status = TaskItemStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<TaskResponse>.Success(new TaskResponse(
            task.Id,
            task.SubjectId,
            subject.Name,
            task.Title,
            task.Description,
            task.DueDateUtc,
            task.Status,
            task.CreatedAtUtc,
            task.CompletedAtUtc));
    }
}
