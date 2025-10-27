using MediatR;
using OnlineLessons.Application.Features.Courses.Common;

namespace OnlineLessons.Application.Features.Courses.Commands.EnrollCourse;

public sealed record EnrollCourseCommand(Guid CourseId) : IRequest<CourseProgressDto>;
