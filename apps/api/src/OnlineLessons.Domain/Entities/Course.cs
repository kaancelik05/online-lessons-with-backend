using OnlineLessons.Domain.Common;
using OnlineLessons.Domain.Enums;

namespace OnlineLessons.Domain.Entities;

public sealed class Course : AuditableEntity
{
    private readonly List<CourseModule> _modules = [];

    private Course() { }

    private Course(
        string title,
        string description,
        string instructorName,
        int durationMinutes,
        CourseDifficulty difficulty)
    {
        Title = title;
        Description = description;
        InstructorName = instructorName;
        DurationMinutes = durationMinutes;
        Difficulty = difficulty;
    }

    public string Title { get; private set; } = default!;

    public string Description { get; private set; } = default!;

    public string InstructorName { get; private set; } = default!;

    public int DurationMinutes { get; private set; }

    public CourseDifficulty Difficulty { get; private set; }

    public IReadOnlyCollection<CourseModule> Modules => _modules.AsReadOnly();

    public static Course Create(
        string title,
        string description,
        string instructorName,
        int durationMinutes,
        CourseDifficulty difficulty)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentException.ThrowIfNullOrWhiteSpace(instructorName);
        ArgumentOutOfRangeException.ThrowIfLessThan(durationMinutes, 1);

        return new Course(
            title.Trim(),
            description.Trim(),
            instructorName.Trim(),
            durationMinutes,
            difficulty);
    }

    public CourseModule AddModule(string name, int order)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfLessThan(order, 1);

        if (_modules.Any(m => m.Order == order))
        {
            throw new InvalidOperationException($"Module order {order} already exists.");
        }

        var module = CourseModule.Create(Id, name.Trim(), order);
        _modules.Add(module);
        return module;
    }
}
