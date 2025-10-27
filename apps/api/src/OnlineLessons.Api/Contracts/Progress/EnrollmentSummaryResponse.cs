namespace OnlineLessons.Api.Contracts.Progress;

public sealed record EnrollmentSummaryResponse(
    Guid CourseId,
    string Title,
    string InstructorName,
    int CompletedLessons,
    int TotalLessons,
    double ProgressPercentage,
    DateTime EnrolledAtUtc,
    DateTime? UpdatedAtUtc);

public sealed record LessonProgressResponse(
    Guid LessonId,
    string Title,
    int Order,
    int DurationMinutes,
    bool IsCompleted,
    int? Score,
    DateTime? CompletedAtUtc);

public sealed record CourseProgressModuleResponse(
    Guid ModuleId,
    string Name,
    int Order,
    IReadOnlyList<LessonProgressResponse> Lessons);

public sealed record CourseProgressResponse(
    Guid CourseId,
    string Title,
    string Description,
    string InstructorName,
    string Difficulty,
    int DurationMinutes,
    IReadOnlyList<CourseProgressModuleResponse> Modules,
    int CompletedLessons,
    int TotalLessons,
    double ProgressPercentage,
    DateTime EnrolledAtUtc,
    DateTime? UpdatedAtUtc);
