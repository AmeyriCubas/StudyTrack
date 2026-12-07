namespace StudyTrack.Application.Interfaces;

/// <summary>
/// Provides the identity of the currently authenticated student.
/// </summary>
public interface ICurrentUserService
{
    Guid? StudentId { get; }
}
