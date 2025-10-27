using OnlineLessons.Domain.Common;

namespace OnlineLessons.Domain.Entities;

public sealed class CourseModule : AuditableEntity
{
    private readonly List<Lesson> _lessons = [];

    private CourseModule() { }

    private CourseModule(Guid courseId, string name, int order)
    {
        CourseId = courseId;
        Name = name;
        Order = order;
    }

    public Guid CourseId { get; private set; }

    public string Name { get; private set; } = default!;

    public int Order { get; private set; }

    public IReadOnlyCollection<Lesson> Lessons => _lessons.AsReadOnly();

    public Course Course { get; private set; } = null!;

    public static CourseModule Create(Guid courseId, string name, int order)
    {
        if (courseId == Guid.Empty)
        {
            throw new ArgumentException("Course id must be provided.", nameof(courseId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfLessThan(order, 1);

        return new CourseModule(courseId, name.Trim(), order);
    }

    public Lesson AddLesson(string title, int order, TimeSpan duration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentOutOfRangeException.ThrowIfLessThan(order, 1);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(duration, TimeSpan.Zero);

        if (_lessons.Any(l => l.Order == order))
        {
            throw new InvalidOperationException($"Lesson order {order} already exists.");
        }

        var lesson = Lesson.Create(Id, title.Trim(), order, duration);
        _lessons.Add(lesson);
        return lesson;
    }
}
