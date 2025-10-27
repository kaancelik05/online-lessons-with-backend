using System.Linq;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineLessons.Application.Abstractions;
using OnlineLessons.Application.Features.Courses.Common;

namespace OnlineLessons.Application.Features.Courses.Queries.GetCourseProgress;

public sealed class GetCourseProgressQueryHandler : IRequestHandler<GetCourseProgressQuery, CourseProgressDto?>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public GetCourseProgressQueryHandler(IApplicationDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task<CourseProgressDto?> Handle(GetCourseProgressQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("User context is missing.");

        var enrollment = await _dbContext.Enrollments
            .AsNoTracking()
            .Where(e => e.UserId == userId && e.CourseId == request.CourseId)
            .Include(e => e.Course)
                .ThenInclude(c => c.Modules)
                    .ThenInclude(m => m.Lessons)
            .Include(e => e.LessonProgressEntries)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        if (enrollment is null)
        {
            return null;
        }

        var modules = enrollment.Course.Modules
            .OrderBy(module => module.Order)
            .Select(module => new CourseProgressModuleDto(
                module.Id,
                module.Name,
                module.Order,
                module.Lessons
                    .OrderBy(lesson => lesson.Order)
                    .Select(lesson =>
                    {
                        var progress = enrollment.LessonProgressEntries.FirstOrDefault(lp => lp.LessonId == lesson.Id);
                        return new LessonProgressDto(
                            lesson.Id,
                            lesson.Title,
                            lesson.Order,
                            (int)lesson.Duration.TotalMinutes,
                            progress?.CompletedAtUtc is not null,
                            progress?.Score,
                            progress?.CompletedAtUtc);
                    })
                    .ToList()))
            .ToList();

        var totalLessons = modules.Sum(m => m.Lessons.Count);
        var completed = modules.Sum(m => m.Lessons.Count(lesson => lesson.IsCompleted));
        var progressPercentage = totalLessons == 0 ? 0d : Math.Round((double)completed / totalLessons * 100d, 2);

        return new CourseProgressDto(
            enrollment.Course.Id,
            enrollment.Course.Title,
            enrollment.Course.Description,
            enrollment.Course.InstructorName,
            enrollment.Course.Difficulty.ToString(),
            enrollment.Course.DurationMinutes,
            modules,
            completed,
            totalLessons,
            progressPercentage,
            enrollment.EnrolledAtUtc,
            enrollment.UpdatedAtUtc);
    }
}
