using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineLessons.Domain.Entities;

namespace OnlineLessons.Infrastructure.Persistence.Configurations;

public sealed class LessonConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.ToTable("lessons");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Title)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(l => l.Order)
            .IsRequired();

        builder.Property(l => l.Duration)
            .IsRequired();
    }
}
