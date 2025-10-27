using OnlineLessons.Domain.Common;

namespace OnlineLessons.Domain.Entities;

public sealed class LessonProgress : AuditableEntity
{
    private LessonProgress() { }

    private LessonProgress(Guid enrollmentId, Guid lessonId)
    {
        EnrollmentId = enrollmentId;
        LessonId = lessonId;
    }

    public Guid EnrollmentId { get; private set; }

    public Guid LessonId { get; private set; }

    public bool IsCompleted => CompletedAtUtc is not null;

    public DateTime? CompletedAtUtc { get; private set; }

    public int? Score { get; private set; }

    public CourseEnrollment Enrollment { get; private set; } = null!;

    public static LessonProgress Create(Guid enrollmentId, Guid lessonId)
    {
        if (enrollmentId == Guid.Empty)
        {
            throw new ArgumentException("Enrollment id must be provided.", nameof(enrollmentId));
        }

        if (lessonId == Guid.Empty)
        {
            throw new ArgumentException("Lesson id must be provided.", nameof(lessonId));
        }

        return new LessonProgress(enrollmentId, lessonId);
    }

    public void UpdateStatus(bool isCompleted, int score)
    {
        if (isCompleted)
        {
            CompletedAtUtc = DateTime.UtcNow;
            Score = score;
        }
        else
        {
            CompletedAtUtc = null;
            Score = score == 0 ? null : score;
        }

        Touch();
    }
}
