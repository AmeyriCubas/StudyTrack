using Microsoft.EntityFrameworkCore;
using StudyTrack.Application.Common;
using StudyTrack.Application.Interfaces;

namespace StudyTrack.Application.Features.Auth.GetCurrentStudent;

public sealed record CurrentStudentResponse(
    Guid StudentId,
    string FullName,
    string Email);

public sealed class GetCurrentStudentHandler
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetCurrentStudentHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<CurrentStudentResponse>> HandleAsync(
        CancellationToken cancellationToken = default)
    {
        if (_currentUser.StudentId is not Guid studentId)
        {
            return Result<CurrentStudentResponse>.Failure(
                "Authentication is required.",
                ErrorType.Unauthorized);
        }

        var student = await _context.Students
            .AsNoTracking()
            .Where(s => s.Id == studentId)
            .Select(s => new CurrentStudentResponse(s.Id, s.FullName, s.Email))
            .FirstOrDefaultAsync(cancellationToken);

        return student is not null
            ? Result<CurrentStudentResponse>.Success(student)
            : Result<CurrentStudentResponse>.Failure("Student not found.", ErrorType.NotFound);
    }
}
