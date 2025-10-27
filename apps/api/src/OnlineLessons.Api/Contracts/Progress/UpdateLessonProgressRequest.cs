namespace OnlineLessons.Api.Contracts.Progress;

public sealed record UpdateLessonProgressRequest(bool IsCompleted, int? Score);
