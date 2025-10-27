namespace OnlineLessons.Application.Features.Courses.Common;

public sealed record EnrollmentSummaryDto(
    Guid CourseId,
    string Title,
    string InstructorName,
    int CompletedLessons,
    int TotalLessons,
    double ProgressPercentage,
    DateTime EnrolledAtUtc,
    DateTime? UpdatedAtUtc);

public sealed record LessonProgressDto(
    Guid LessonId,
    string Title,
    int Order,
    int DurationMinutes,
    bool IsCompleted,
    int? Score,
    DateTime? CompletedAtUtc);

public sealed record CourseProgressModuleDto(
    Guid ModuleId,
    string Name,
    int Order,
    IReadOnlyList<LessonProgressDto> Lessons);

public sealed record CourseProgressDto(
    Guid CourseId,
    string Title,
    string Description,
    string InstructorName,
    string Difficulty,
    int DurationMinutes,
    IReadOnlyList<CourseProgressModuleDto> Modules,
    int CompletedLessons,
    int TotalLessons,
    double ProgressPercentage,
    DateTime EnrolledAtUtc,
    DateTime? UpdatedAtUtc);
