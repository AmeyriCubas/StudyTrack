using StudyTrack.Application.Common;
using StudyTrack.Application.Interfaces;
using StudyTrack.Domain.Entities;

namespace StudyTrack.Application.Features.Subjects.CreateSubject;

public sealed record CreateSubjectCommand(
    string Name,
    string? Code);

public sealed class CreateSubjectHandler
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateSubjectHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result<SubjectResponse>> HandleAsync(
        CreateSubjectCommand command,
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

        var (name, code) = validation.Value;

        var subject = new Subject
        {
            Id = Guid.NewGuid(),
            StudentId = studentId,
            Name = name,
            Code = code,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Subjects.Add(subject);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<SubjectResponse>.Success(
            new SubjectResponse(subject.Id, subject.Name, subject.Code, subject.CreatedAtUtc));
    }
}
