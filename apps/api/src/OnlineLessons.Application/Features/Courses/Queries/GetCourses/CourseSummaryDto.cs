namespace OnlineLessons.Application.Features.Courses.Queries.GetCourses;

public sealed record CourseSummaryDto(
    Guid Id,
    string Title,
    string InstructorName,
    string Difficulty,
    int DurationMinutes,
    int ModuleCount,
    int LessonCount);
