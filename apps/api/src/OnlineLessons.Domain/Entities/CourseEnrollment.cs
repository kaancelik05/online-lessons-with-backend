using OnlineLessons.Domain.Common;

namespace OnlineLessons.Domain.Entities;

public sealed class CourseEnrollment : AuditableEntity
{
    private readonly List<LessonProgress> _lessonProgress = [];

    private CourseEnrollment() { }

    private CourseEnrollment(Guid userId, Guid courseId)
    {
        UserId = userId;
        CourseId = courseId;
    }

    public Guid UserId { get; private set; }

    public Guid CourseId { get; private set; }

    public DateTime EnrolledAtUtc { get; private set; } = DateTime.UtcNow;

    public bool IsCompleted => _lessonProgress.All(l => l.CompletedAtUtc is not null);

    public IReadOnlyCollection<LessonProgress> LessonProgressEntries => _lessonProgress.AsReadOnly();

    public Course Course { get; private set; } = null!;

    public User Learner { get; private set; } = null!;

    public static CourseEnrollment Create(User user, Course course)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(course);

        return new CourseEnrollment(user.Id, course.Id);
    }

    public LessonProgress TrackLesson(Guid lessonId, bool isCompleted, int score, out bool isNew)
    {
        if (lessonId == Guid.Empty)
        {
            throw new ArgumentException("Lesson id must be provided.", nameof(lessonId));
        }

        var progress = _lessonProgress.SingleOrDefault(lp => lp.LessonId == lessonId);

        if (progress is null)
        {
            progress = LessonProgress.Create(Id, lessonId);
            _lessonProgress.Add(progress);
            isNew = true;
        }
        else
        {
            isNew = false;
        }

        progress.UpdateStatus(isCompleted, score);
        Touch();
        return progress;
    }
}
