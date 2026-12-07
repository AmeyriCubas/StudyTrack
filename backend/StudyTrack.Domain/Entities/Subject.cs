namespace StudyTrack.Domain.Entities;

/// <summary>
/// Represents an academic subject belonging to a student.
/// </summary>
public class Subject
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public Student Student { get; set; } = null!;
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
