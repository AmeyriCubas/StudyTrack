using Microsoft.EntityFrameworkCore;
using StudyTrack.Application.Interfaces;
using StudyTrack.Domain.Entities;

namespace StudyTrack.Infrastructure.Data;

/// <summary>
/// Entity Framework Core database context for StudyTrack.
/// </summary>
public class StudyTrackDbContext : DbContext, IApplicationDbContext
{
    public StudyTrackDbContext(DbContextOptions<StudyTrackDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StudyTrackDbContext).Assembly);
    }
}
