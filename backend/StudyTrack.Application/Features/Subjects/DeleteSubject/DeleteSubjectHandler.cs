using Microsoft.EntityFrameworkCore;
using StudyTrack.Application.Common;
using StudyTrack.Application.Interfaces;

namespace StudyTrack.Application.Features.Subjects.DeleteSubject;

public sealed class DeleteSubjectHandler
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public DeleteSubjectHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result> HandleAsync(
        Guid subjectId,
        CancellationToken cancellationToken = default)
    {
        if (_currentUser.StudentId is not Guid studentId)
        {
            return Result.Failure(
                "Authentication is required.",
                ErrorType.Unauthorized);
        }

        var subject = await _context.Subjects
            .FirstOrDefaultAsync(
                s => s.Id == subjectId && s.StudentId == studentId,
                cancellationToken);

        if (subject is null)
        {
            return Result.Failure(
                "Subject not found.",
                ErrorType.NotFound);
        }

        _context.Subjects.Remove(subject);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
