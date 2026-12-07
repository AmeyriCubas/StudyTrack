namespace StudyTrack.Application.Features.Subjects;

public sealed record SubjectResponse(
    Guid Id,
    string Name,
    string? Code,
    DateTime CreatedAtUtc);
