namespace StudyTrack.Application.Interfaces;

/// <summary>
/// Hashes and verifies student passwords.
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}
