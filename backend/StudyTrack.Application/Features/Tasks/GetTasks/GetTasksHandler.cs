using Microsoft.EntityFrameworkCore;
using StudyTrack.Application.Common;
using StudyTrack.Application.Interfaces;
using StudyTrack.Domain.Enums;

namespace StudyTrack.Application.Features.Tasks.GetTasks;

public sealed record GetTasksQuery(
    TaskItemStatus? Status = null,
    Guid? SubjectId = null);

public sealed class GetTasksHandler
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetTasksHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<IReadOnlyList<TaskResponse>>> HandleAsync(
        GetTasksQuery query,
        CancellationToken cancellationToken = default)
    {
        if (_currentUser.StudentId is not Guid studentId)
        {
            return Result<IReadOnlyList<TaskResponse>>.Failure(
                "Authentication is required.",
                ErrorType.Unauthorized);
        }

        var tasksQuery = _context.Tasks
            .AsNoTracking()
            .Where(t => t.Subject.StudentId == studentId);

        if (query.Status is TaskItemStatus status)
        {
            tasksQuery = tasksQuery.Where(t => t.Status == status);
        }

        if (query.SubjectId is Guid subjectId)
        {
            tasksQuery = tasksQuery.Where(t => t.SubjectId == subjectId);
        }

        var tasks = await tasksQuery
            .OrderBy(t => t.DueDateUtc)
            .ThenBy(t => t.CreatedAtUtc)
            .Select(t => new TaskResponse(
                t.Id,
                t.SubjectId,
                t.Subject.Name,
                t.Title,
                t.Description,
                t.DueDateUtc,
                t.Status,
                t.CreatedAtUtc,
                t.CompletedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TaskResponse>>.Success(tasks);
    }
}
