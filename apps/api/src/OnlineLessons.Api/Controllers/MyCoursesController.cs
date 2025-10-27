using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineLessons.Api.Contracts.Progress;
using OnlineLessons.Application.Features.Courses.Commands.EnrollCourse;
using OnlineLessons.Application.Features.Courses.Commands.UpdateLessonProgress;
using OnlineLessons.Application.Features.Courses.Common;
using OnlineLessons.Application.Features.Courses.Queries.GetCourseProgress;
using OnlineLessons.Application.Features.Courses.Queries.GetEnrolledCourses;

namespace OnlineLessons.Api.Controllers;

[Authorize]
[Route("api/me/courses")]
public sealed class MyCoursesController : ApiControllerBase
{
    private readonly ISender _sender;

    public MyCoursesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EnrollmentSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EnrollmentSummaryResponse>>> GetEnrollments(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetEnrolledCoursesQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(result.Select(MapToResponse).ToList());
    }

    [HttpPost("{courseId:guid}/enroll")]
    [ProducesResponseType(typeof(CourseProgressResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CourseProgressResponse>> Enroll(Guid courseId, CancellationToken cancellationToken)
    {
        var progress = await _sender.Send(new EnrollCourseCommand(courseId), cancellationToken).ConfigureAwait(false);
        return Ok(MapToResponse(progress));
    }

    [HttpGet("{courseId:guid}")]
    [ProducesResponseType(typeof(CourseProgressResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseProgressResponse>> GetProgress(Guid courseId, CancellationToken cancellationToken)
    {
        var progress = await _sender.Send(new GetCourseProgressQuery(courseId), cancellationToken).ConfigureAwait(false);

        if (progress is null)
        {
            return NotFound();
        }

        return Ok(MapToResponse(progress));
    }

    [HttpPost("{courseId:guid}/lessons/{lessonId:guid}/progress")]
    [ProducesResponseType(typeof(CourseProgressResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CourseProgressResponse>> UpdateProgress(
        Guid courseId,
        Guid lessonId,
        [FromBody] UpdateLessonProgressRequest request,
        CancellationToken cancellationToken)
    {
        var progress = await _sender.Send(
            new UpdateLessonProgressCommand(courseId, lessonId, request.IsCompleted, request.Score),
            cancellationToken).ConfigureAwait(false);

        return Ok(MapToResponse(progress));
    }

    private static EnrollmentSummaryResponse MapToResponse(EnrollmentSummaryDto dto) =>
        new(dto.CourseId, dto.Title, dto.InstructorName, dto.CompletedLessons, dto.TotalLessons, dto.ProgressPercentage, dto.EnrolledAtUtc, dto.UpdatedAtUtc);

    private static CourseProgressResponse MapToResponse(CourseProgressDto dto) =>
        new(
            dto.CourseId,
            dto.Title,
            dto.Description,
            dto.InstructorName,
            dto.Difficulty,
            dto.DurationMinutes,
            dto.Modules.Select(MapModule).ToList(),
            dto.CompletedLessons,
            dto.TotalLessons,
            dto.ProgressPercentage,
            dto.EnrolledAtUtc,
            dto.UpdatedAtUtc);

    private static CourseProgressModuleResponse MapModule(CourseProgressModuleDto module) =>
        new(
            module.ModuleId,
            module.Name,
            module.Order,
            module.Lessons.Select(MapLesson).ToList());

    private static LessonProgressResponse MapLesson(LessonProgressDto lesson) =>
        new(
            lesson.LessonId,
            lesson.Title,
            lesson.Order,
            lesson.DurationMinutes,
            lesson.IsCompleted,
            lesson.Score,
            lesson.CompletedAtUtc);
}
