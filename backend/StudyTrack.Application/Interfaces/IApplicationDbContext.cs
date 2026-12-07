using Microsoft.EntityFrameworkCore;
using StudyTrack.Domain.Entities;

namespace StudyTrack.Application.Interfaces;

/// <summary>
/// Abstraction of the database context used by Application use cases.
/// Keeps Application decoupled from Infrastructure and PostgreSQL-specific details.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<Student> Students { get; }
    DbSet<Subject> Subjects { get; }
    DbSet<TaskItem> Tasks { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
