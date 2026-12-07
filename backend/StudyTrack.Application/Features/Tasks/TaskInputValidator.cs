using StudyTrack.Application.Common;

namespace StudyTrack.Application.Features.Tasks;

/// <summary>
/// Shared normalization and validation for task inputs across create and update slices.
/// </summary>
internal static class TaskInputValidator
{
    public static Result<(string Title, string? Description, DateTime DueDateUtc)> ValidateAndNormalize(
        Guid subjectId,
        string title,
        string? description,
        DateTime dueDate)
    {
        if (subjectId == Guid.Empty)
        {
            return Result<(string, string?, DateTime)>.Failure(
                "SubjectId is required.",
                ErrorType.Validation);
        }

        var normalizedTitle = title.Trim();
        if (string.IsNullOrWhiteSpace(normalizedTitle) || normalizedTitle.Length > 200)
        {
            return Result<(string, string?, DateTime)>.Failure(
                "Task title is required and must not exceed 200 characters.",
                ErrorType.Validation);
        }

        var normalizedDescription = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        if (normalizedDescription is not null && normalizedDescription.Length > 2000)
        {
            return Result<(string, string?, DateTime)>.Failure(
                "Task description must not exceed 2000 characters.",
                ErrorType.Validation);
        }

        if (dueDate == default)
        {
            return Result<(string, string?, DateTime)>.Failure(
                "A valid due date is required.",
                ErrorType.Validation);
        }

        var dueDateUtc = dueDate.Kind switch
        {
            DateTimeKind.Utc => dueDate,
            DateTimeKind.Local => dueDate.ToUniversalTime(),
            _ => DateTime.SpecifyKind(dueDate, DateTimeKind.Utc)
        };

        return Result<(string, string?, DateTime)>.Success(
            (normalizedTitle, normalizedDescription, dueDateUtc));
    }
}
