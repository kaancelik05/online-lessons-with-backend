using MediatR;
using OnlineLessons.Application.Features.Courses.Common;

namespace OnlineLessons.Application.Features.Courses.Queries.GetCourseProgress;

public sealed record GetCourseProgressQuery(Guid CourseId) : IRequest<CourseProgressDto?>;
