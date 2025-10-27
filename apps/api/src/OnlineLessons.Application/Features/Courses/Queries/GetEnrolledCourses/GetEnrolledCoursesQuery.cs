using MediatR;
using OnlineLessons.Application.Features.Courses.Common;

namespace OnlineLessons.Application.Features.Courses.Queries.GetEnrolledCourses;

public sealed record GetEnrolledCoursesQuery() : IRequest<IReadOnlyList<EnrollmentSummaryDto>>;
