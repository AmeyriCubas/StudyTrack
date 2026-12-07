using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudyTrack.Domain.Entities;

namespace StudyTrack.Infrastructure.Data.Configurations;

public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        builder.ToTable("subjects");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(s => s.Code)
            .HasMaxLength(30);

        builder.Property(s => s.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(s => s.StudentId);

        builder.HasOne(s => s.Student)
            .WithMany(st => st.Subjects)
            .HasForeignKey(s => s.StudentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
