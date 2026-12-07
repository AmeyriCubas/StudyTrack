using Microsoft.EntityFrameworkCore;
using StudyTrack.Application.Common;
using StudyTrack.Application.Interfaces;

namespace StudyTrack.Application.Features.Subjects.UpdateSubject;

public sealed record UpdateSubjectCommand(
    Guid SubjectId,
    string Name,
    string? Code);

public sealed class UpdateSubjectHandler
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UpdateSubjectHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<SubjectResponse>> HandleAsync(
        UpdateSubjectCommand command,
        CancellationToken cancellationToken = default)
    {
        if (_currentUser.StudentId is not Guid studentId)
        {
            return Result<SubjectResponse>.Failure(
                "Authentication is required.",
                ErrorType.Unauthorized);
        }

        var validation = SubjectInputValidator.ValidateAndNormalize(command.Name, command.Code);
        if (!validation.IsSuccess)
        {
            return Result<SubjectResponse>.Failure(
                validation.ErrorMessage!,
                validation.ErrorType!.Value);
        }

        var subject = await _context.Subjects
            .FirstOrDefaultAsync(
                s => s.Id == command.SubjectId && s.StudentId == studentId,
                cancellationToken);

        if (subject is null)
        {
            return Result<SubjectResponse>.Failure(
                "Subject not found.",
                ErrorType.NotFound);
        }

        var (name, code) = validation.Value;
        subject.Name = name;
        subject.Code = code;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<SubjectResponse>.Success(
            new SubjectResponse(subject.Id, subject.Name, subject.Code, subject.CreatedAtUtc));
    }
}
