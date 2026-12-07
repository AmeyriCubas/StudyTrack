namespace StudyTrack.Domain.Entities;

/// <summary>
/// Represents a university student registered in StudyTrack.
/// </summary>
public class Student
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }

    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
