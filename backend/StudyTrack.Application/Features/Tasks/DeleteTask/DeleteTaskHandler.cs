using Microsoft.EntityFrameworkCore;
using StudyTrack.Application.Common;
using StudyTrack.Application.Interfaces;

namespace StudyTrack.Application.Features.Tasks.DeleteTask;

public sealed class DeleteTaskHandler
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public DeleteTaskHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result> HandleAsync(
        Guid taskId,
        CancellationToken cancellationToken = default)
    {
        if (_currentUser.StudentId is not Guid studentId)
        {
            return Result.Failure(
                "Authentication is required.",
                ErrorType.Unauthorized);
        }

        var task = await _context.Tasks
            .FirstOrDefaultAsync(
                t => t.Id == taskId && t.Subject.StudentId == studentId,
                cancellationToken);

        if (task is null)
        {
            return Result.Failure(
                "Task not found.",
                ErrorType.NotFound);
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
