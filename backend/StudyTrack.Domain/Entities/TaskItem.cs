using StudyTrack.Domain.Enums;

namespace StudyTrack.Domain.Entities;

/// <summary>
/// Represents an academic task associated with a student's subject.
/// </summary>
public class TaskItem
{
    public Guid Id { get; set; }
    public Guid SubjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime DueDateUtc { get; set; }
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }

    public Subject Subject { get; set; } = null!;
}
