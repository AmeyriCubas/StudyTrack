namespace StudyTrack.Application.Features.Auth;

public sealed record AuthResponse(
    string Token,
    Guid StudentId,
    string FullName,
    string Email);
