using OnlineLessons.Domain.Common;

namespace OnlineLessons.Domain.Entities;

public sealed class Lesson : AuditableEntity
{
    private Lesson() { }

    private Lesson(Guid moduleId, string title, int order, TimeSpan duration)
    {
        ModuleId = moduleId;
        Title = title;
        Order = order;
        Duration = duration;
    }

    public Guid ModuleId { get; private set; }

    public string Title { get; private set; } = default!;

    public int Order { get; private set; }

    public TimeSpan Duration { get; private set; }

    public CourseModule Module { get; private set; } = null!;

    public static Lesson Create(Guid moduleId, string title, int order, TimeSpan duration)
    {
        if (moduleId == Guid.Empty)
        {
            throw new ArgumentException("Module id must be provided.", nameof(moduleId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentOutOfRangeException.ThrowIfLessThan(order, 1);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(duration, TimeSpan.Zero);

        return new Lesson(moduleId, title.Trim(), order, duration);
    }
}
