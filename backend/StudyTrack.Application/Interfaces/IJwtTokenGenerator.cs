using StudyTrack.Domain.Entities;

namespace StudyTrack.Application.Interfaces;

/// <summary>
/// Generates signed JWT access tokens for authenticated students.
/// </summary>
public interface IJwtTokenGenerator
{
    string GenerateToken(Student student);
}
