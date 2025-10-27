using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineLessons.Application.Abstractions;
using System.Linq;

namespace OnlineLessons.Application.Features.Courses.Queries.GetCourses;

public sealed class GetCoursesQueryHandler : IRequestHandler<GetCoursesQuery, IReadOnlyList<CourseSummaryDto>>
{
    private readonly IApplicationDbContext _dbContext;

    public GetCoursesQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<CourseSummaryDto>> Handle(GetCoursesQuery request, CancellationToken cancellationToken)
    {
        var courses = await _dbContext.Courses
            .AsNoTracking()
            .OrderBy(course => course.Title)
            .Select(course => new CourseSummaryDto(
                course.Id,
                course.Title,
                course.InstructorName,
                course.Difficulty.ToString(),
                course.DurationMinutes,
                course.Modules.Count,
                course.Modules.Sum(module => module.Lessons.Count)))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return courses;
    }
}
