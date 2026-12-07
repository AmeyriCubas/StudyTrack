using Microsoft.EntityFrameworkCore;
using StudyTrack.Application.Common;
using StudyTrack.Application.Interfaces;

namespace StudyTrack.Application.Features.Subjects.GetSubjects;

public sealed class GetSubjectsHandler
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetSubjectsHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<IReadOnlyList<SubjectResponse>>> HandleAsync(
        CancellationToken cancellationToken = default)
    {
        if (_currentUser.StudentId is not Guid studentId)
        {
            return Result<IReadOnlyList<SubjectResponse>>.Failure(
                "Authentication is required.",
                ErrorType.Unauthorized);
        }

        var subjects = await _context.Subjects
            .AsNoTracking()
            .Where(s => s.StudentId == studentId)
            .OrderBy(s => s.Name)
            .Select(s => new SubjectResponse(s.Id, s.Name, s.Code, s.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<SubjectResponse>>.Success(subjects);
    }
}
