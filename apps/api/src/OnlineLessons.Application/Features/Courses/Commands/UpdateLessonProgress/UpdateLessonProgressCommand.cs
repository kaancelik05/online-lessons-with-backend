using MediatR;
using OnlineLessons.Application.Features.Courses.Common;

namespace OnlineLessons.Application.Features.Courses.Commands.UpdateLessonProgress;

public sealed record UpdateLessonProgressCommand(
    Guid CourseId,
    Guid LessonId,
    bool IsCompleted,
    int? Score) : IRequest<CourseProgressDto>;
