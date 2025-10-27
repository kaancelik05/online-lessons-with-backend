using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineLessons.Domain.Entities;

namespace OnlineLessons.Infrastructure.Persistence.Configurations;

public sealed class CourseModuleConfiguration : IEntityTypeConfiguration<CourseModule>
{
    public void Configure(EntityTypeBuilder<CourseModule> builder)
    {
        builder.ToTable("course_modules");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(m => m.Order)
            .IsRequired();

        builder.Navigation(m => m.Lessons).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(m => m.Lessons)
            .WithOne(l => l.Module)
            .HasForeignKey(lesson => lesson.ModuleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
