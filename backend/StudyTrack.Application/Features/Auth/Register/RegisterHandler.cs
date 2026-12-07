using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using StudyTrack.Application.Common;
using StudyTrack.Application.Interfaces;
using StudyTrack.Domain.Entities;

namespace StudyTrack.Application.Features.Auth.Register;

public sealed record RegisterCommand(
    string FullName,
    string Email,
    string Password);

public sealed class RegisterHandler
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public RegisterHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<Result<AuthResponse>> HandleAsync(
        RegisterCommand command,
        CancellationToken cancellationToken = default)
    {
        var fullName = command.FullName.Trim();
        var email = command.Email.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 150)
        {
            return Result<AuthResponse>.Failure(
                "Full name is required and must not exceed 150 characters.",
                ErrorType.Validation);
        }

        if (string.IsNullOrWhiteSpace(email) || email.Length > 255 || !IsValidEmail(email))
        {
            return Result<AuthResponse>.Failure(
                "A valid email address is required.",
                ErrorType.Validation);
        }

        if (string.IsNullOrWhiteSpace(command.Password) || command.Password.Length < 6)
        {
            return Result<AuthResponse>.Failure(
                "Password must be at least 6 characters long.",
                ErrorType.Validation);
        }

        var emailExists = await _context.Students
            .AnyAsync(s => s.Email == email, cancellationToken);

        if (emailExists)
        {
            return Result<AuthResponse>.Failure(
                "An account with this email already exists.",
                ErrorType.Conflict);
        }

        var student = new Student
        {
            Id = Guid.NewGuid(),
            FullName = fullName,
            Email = email,
            PasswordHash = _passwordHasher.Hash(command.Password),
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync(cancellationToken);

        var token = _jwtTokenGenerator.GenerateToken(student);
        return Result<AuthResponse>.Success(
            new AuthResponse(token, student.Id, student.FullName, student.Email));
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);
            return address.Address == email;
        }
        catch
        {
            return false;
        }
    }
}
