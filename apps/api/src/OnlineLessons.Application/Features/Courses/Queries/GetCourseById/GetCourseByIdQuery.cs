using MediatR;

namespace OnlineLessons.Application.Features.Courses.Queries.GetCourseById;

public sealed record GetCourseByIdQuery(Guid CourseId) : IRequest<CourseDetailDto?>;
