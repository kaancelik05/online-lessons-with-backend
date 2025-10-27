using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineLessons.Domain.Entities;

namespace OnlineLessons.Infrastructure.Persistence.Configurations;

public sealed class CourseEnrollmentConfiguration : IEntityTypeConfiguration<CourseEnrollment>
{
    public void Configure(EntityTypeBuilder<CourseEnrollment> builder)
    {
        builder.ToTable("course_enrollments");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.EnrolledAtUtc)
            .IsRequired();

        builder.HasIndex(e => new { e.UserId, e.CourseId }).IsUnique();

        builder.Navigation(e => e.LessonProgressEntries)
            .HasField("_lessonProgress")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(e => e.LessonProgressEntries)
            .WithOne(lp => lp.Enrollment)
            .HasForeignKey(progress => progress.EnrollmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Course)
            .WithMany()
            .HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Learner)
            .WithMany(learner => learner.Enrollments)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
