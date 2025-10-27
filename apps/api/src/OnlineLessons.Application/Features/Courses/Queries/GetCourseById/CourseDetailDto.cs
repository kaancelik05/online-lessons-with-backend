namespace OnlineLessons.Application.Features.Courses.Queries.GetCourseById;

public sealed record CourseDetailDto(
    Guid Id,
    string Title,
    string Description,
    string InstructorName,
    string Difficulty,
    int DurationMinutes,
    IReadOnlyList<CourseModuleDto> Modules);

public sealed record CourseModuleDto(
    Guid Id,
    string Name,
    int Order,
    IReadOnlyList<LessonDto> Lessons);

public sealed record LessonDto(
    Guid Id,
    string Title,
    int Order,
    int DurationMinutes);
