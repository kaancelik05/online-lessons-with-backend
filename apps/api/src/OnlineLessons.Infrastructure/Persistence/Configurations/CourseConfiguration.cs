using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineLessons.Domain.Entities;

namespace OnlineLessons.Infrastructure.Persistence.Configurations;

public sealed class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("courses");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Title)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(c => c.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(c => c.InstructorName)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(c => c.DurationMinutes)
            .IsRequired();

        builder.Property(c => c.Difficulty)
            .HasConversion<int>()
            .IsRequired();

        builder.Navigation(c => c.Modules).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(c => c.Modules)
            .WithOne(m => m.Course)
            .HasForeignKey(module => module.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
