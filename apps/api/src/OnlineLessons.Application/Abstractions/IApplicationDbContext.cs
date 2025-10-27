using OnlineLessons.Domain.Entities;

namespace OnlineLessons.Application.Abstractions;

public interface IApplicationDbContext
{
    IQueryable<Course> Courses { get; }
    IQueryable<CourseModule> CourseModules { get; }
    IQueryable<Lesson> Lessons { get; }
    IQueryable<User> Learners { get; }
    IQueryable<CourseEnrollment> Enrollments { get; }
    IQueryable<LessonProgress> LessonProgressEntries { get; }

    Task AddAsync<T>(T entity, CancellationToken cancellationToken = default)
        where T : class;

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
