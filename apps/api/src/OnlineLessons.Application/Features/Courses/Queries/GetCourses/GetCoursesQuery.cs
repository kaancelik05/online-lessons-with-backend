using MediatR;

namespace OnlineLessons.Application.Features.Courses.Queries.GetCourses;

public sealed record GetCoursesQuery() : IRequest<IReadOnlyList<CourseSummaryDto>>;
