using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudyTrack.Application.Interfaces;
using StudyTrack.Infrastructure.Auth;
using StudyTrack.Infrastructure.Data;

namespace StudyTrack.Infrastructure;

/// <summary>
/// Registers Infrastructure layer services into the dependency injection container.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PostgresConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'PostgresConnection' was not found.");

        services.AddDbContext<StudyTrackDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<StudyTrackDbContext>());

        var jwtOptions = ReadJwtOptions(configuration);
        services.AddSingleton(jwtOptions);
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }

    public static JwtOptions ReadJwtOptions(IConfiguration configuration)
    {
        var section = configuration.GetSection(JwtOptions.SectionName);
        var secretKey = section["SecretKey"];
        var issuer = section["Issuer"];
        var audience = section["Audience"];

        if (string.IsNullOrWhiteSpace(secretKey) || secretKey.Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:SecretKey must be configured and contain at least 32 characters.");
        }

        if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience))
        {
            throw new InvalidOperationException(
                "Jwt:Issuer and Jwt:Audience must be configured.");
        }

        var expirationMinutes = int.TryParse(section["ExpirationMinutes"], out var parsed) && parsed > 0
            ? parsed
            : 60;

        return new JwtOptions
        {
            SecretKey = secretKey,
            Issuer = issuer,
            Audience = audience,
            ExpirationMinutes = expirationMinutes
        };
    }
}
