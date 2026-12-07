using Microsoft.EntityFrameworkCore;
using StudyTrack.Application.Common;
using StudyTrack.Application.Interfaces;

namespace StudyTrack.Application.Features.Auth.Login;

public sealed record LoginCommand(
    string Email,
    string Password);

public sealed class LoginHandler
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<Result<AuthResponse>> HandleAsync(
        LoginCommand command,
        CancellationToken cancellationToken = default)
    {
        var email = command.Email.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(command.Password))
        {
            return Result<AuthResponse>.Failure(
                "Email and password are required.",
                ErrorType.Validation);
        }

        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Email == email, cancellationToken);

        if (student is null || !_passwordHasher.Verify(command.Password, student.PasswordHash))
        {
            return Result<AuthResponse>.Failure(
                "Invalid email or password.",
                ErrorType.Unauthorized);
        }

        var token = _jwtTokenGenerator.GenerateToken(student);
        return Result<AuthResponse>.Success(
            new AuthResponse(token, student.Id, student.FullName, student.Email));
    }
}
