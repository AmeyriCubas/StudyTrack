namespace StudyTrack.Domain.Enums;

/// <summary>
/// Represents the completion status of an academic task.
/// Named TaskItemStatus to avoid ambiguity with System.Threading.Tasks.TaskStatus.
/// </summary>
public enum TaskItemStatus
{
    Pending = 0,
    Completed = 1
}
