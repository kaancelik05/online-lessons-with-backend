using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineLessons.Application.Features.Courses.Queries.GetCourseById;
using OnlineLessons.Application.Features.Courses.Queries.GetCourses;

namespace OnlineLessons.Api.Controllers;

public sealed class CoursesController : ApiControllerBase
{
    private readonly ISender _sender;

    public CoursesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CourseSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CourseSummaryDto>>> GetCourses(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCoursesQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    [HttpGet("{courseId:guid}")]
    [ProducesResponseType(typeof(CourseDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseDetailDto>> GetCourse(Guid courseId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCourseByIdQuery(courseId), cancellationToken).ConfigureAwait(false);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }
}
