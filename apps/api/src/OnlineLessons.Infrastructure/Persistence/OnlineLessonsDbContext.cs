using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineLessons.Application.Abstractions;
using OnlineLessons.Domain.Common;
using OnlineLessons.Infrastructure.Identity;
using OnlineLessons.Domain.Entities;

namespace OnlineLessons.Infrastructure.Persistence;

public sealed class OnlineLessonsDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IApplicationDbContext
{
    private readonly IDateTimeProvider _dateTimeProvider;

    public OnlineLessonsDbContext(
        DbContextOptions<OnlineLessonsDbContext> options,
        IDateTimeProvider dateTimeProvider)
        : base(options)
    {
        _dateTimeProvider = dateTimeProvider;
    }

    public DbSet<Course> Courses => Set<Course>();

    public DbSet<CourseModule> CourseModules => Set<CourseModule>();

    public DbSet<Lesson> Lessons => Set<Lesson>();

    public DbSet<User> Learners => Set<User>();

    public DbSet<CourseEnrollment> Enrollments => Set<CourseEnrollment>();

    public DbSet<LessonProgress> LessonProgressEntries => Set<LessonProgress>();

    IQueryable<Course> IApplicationDbContext.Courses => Courses.AsQueryable();

    IQueryable<CourseModule> IApplicationDbContext.CourseModules => CourseModules.AsQueryable();

    IQueryable<Lesson> IApplicationDbContext.Lessons => Lessons.AsQueryable();

    IQueryable<User> IApplicationDbContext.Learners => Learners.AsQueryable();

    IQueryable<CourseEnrollment> IApplicationDbContext.Enrollments => Enrollments.AsQueryable();

    IQueryable<LessonProgress> IApplicationDbContext.LessonProgressEntries => LessonProgressEntries.AsQueryable();

    async Task IApplicationDbContext.AddAsync<T>(T entity, CancellationToken cancellationToken)
        where T : class
    {
        await Set<T>().AddAsync(entity, cancellationToken).ConfigureAwait(false);
    }

    async Task<int> IApplicationDbContext.SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        UpdateAuditFields();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    public override int SaveChanges()
    {
        UpdateAuditFields();
        return base.SaveChanges();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OnlineLessonsDbContext).Assembly);
    }

    private void UpdateAuditFields()
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Property(e => e.CreatedAtUtc).CurrentValue = _dateTimeProvider.UtcNow;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Property(e => e.UpdatedAtUtc).CurrentValue = _dateTimeProvider.UtcNow;
            }
        }
    }
}
