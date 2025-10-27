using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineLessons.Domain.Entities;

namespace OnlineLessons.Infrastructure.Persistence.Configurations;

public sealed class LessonProgressConfiguration : IEntityTypeConfiguration<LessonProgress>
{
    public void Configure(EntityTypeBuilder<LessonProgress> builder)
    {
        builder.ToTable("lesson_progress");

        builder.HasKey(progress => progress.Id);

        builder.Property(progress => progress.LessonId)
            .IsRequired();

        builder.HasIndex(progress => new { progress.EnrollmentId, progress.LessonId })
            .IsUnique();

        builder.Navigation(progress => progress.Enrollment)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasOne(progress => progress.Enrollment)
            .WithMany(enrollment => enrollment.LessonProgressEntries)
            .HasForeignKey(progress => progress.EnrollmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
