using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineLessons.Application.Abstractions;
using System.Linq;

namespace OnlineLessons.Application.Features.Courses.Queries.GetCourseById;

public sealed class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, CourseDetailDto?>
{
    private readonly IApplicationDbContext _dbContext;

    public GetCourseByIdQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CourseDetailDto?> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
    {
        var course = await _dbContext.Courses
            .AsNoTracking()
            .Where(c => c.Id == request.CourseId)
            .Select(course => new CourseDetailDto(
                course.Id,
                course.Title,
                course.Description,
                course.InstructorName,
                course.Difficulty.ToString(),
                course.DurationMinutes,
                course.Modules
                    .OrderBy(module => module.Order)
                    .Select(module => new CourseModuleDto(
                        module.Id,
                        module.Name,
                        module.Order,
                        module.Lessons
                            .OrderBy(lesson => lesson.Order)
                            .Select(lesson => new LessonDto(
                                lesson.Id,
                                lesson.Title,
                                lesson.Order,
                                (int)lesson.Duration.TotalMinutes))
                            .ToList()))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        return course;
    }
}
