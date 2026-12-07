using StudyTrack.Domain.Enums;

namespace StudyTrack.Application.Features.Tasks;

public sealed record TaskResponse(
    Guid Id,
    Guid SubjectId,
    string SubjectName,
    string Title,
    string? Description,
    DateTime DueDateUtc,
    TaskItemStatus Status,
    DateTime CreatedAtUtc,
    DateTime? CompletedAtUtc);
