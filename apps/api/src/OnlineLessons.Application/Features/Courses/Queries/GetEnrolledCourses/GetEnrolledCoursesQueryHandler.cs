using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineLessons.Application.Abstractions;
using OnlineLessons.Application.Features.Courses.Common;

namespace OnlineLessons.Application.Features.Courses.Queries.GetEnrolledCourses;

public sealed class GetEnrolledCoursesQueryHandler : IRequestHandler<GetEnrolledCoursesQuery, IReadOnlyList<EnrollmentSummaryDto>>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public GetEnrolledCoursesQueryHandler(IApplicationDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task<IReadOnlyList<EnrollmentSummaryDto>> Handle(GetEnrolledCoursesQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("User context is missing.");

        var enrollments = await _dbContext.Enrollments
            .AsNoTracking()
            .Where(e => e.UserId == userId)
            .Select(e => new
            {
                e.CourseId,
                e.EnrolledAtUtc,
                e.UpdatedAtUtc,
                Course = e.Course,
                CompletedCount = e.LessonProgressEntries.Count(lp => lp.CompletedAtUtc != null),
                TotalLessons = e.Course.Modules.SelectMany(m => m.Lessons).Count()
            })
            .OrderBy(e => e.Course.Title)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return enrollments
            .Select(e =>
            {
                var totalLessons = e.TotalLessons;
                var completed = e.CompletedCount;
                var progress = totalLessons == 0 ? 0d : Math.Round((double)completed / totalLessons * 100d, 2);
                return new EnrollmentSummaryDto(
                    e.CourseId,
                    e.Course.Title,
                    e.Course.InstructorName,
                    completed,
                    totalLessons,
                    progress,
                    e.EnrolledAtUtc,
                    e.UpdatedAtUtc);
            })
            .ToList();
    }
}
