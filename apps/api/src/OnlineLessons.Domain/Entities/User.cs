using OnlineLessons.Domain.Common;
using OnlineLessons.Domain.ValueObjects;

namespace OnlineLessons.Domain.Entities;

public sealed class User : AuditableEntity
{
    private readonly List<CourseEnrollment> _enrollments = [];

    private User() { }

    private User(Guid id, Email email, string displayName)
    {
        Id = id;
        Email = email;
        DisplayName = displayName;
    }

    public Email Email { get; private set; } = null!;

    public string DisplayName { get; private set; } = null!;

    public IReadOnlyCollection<CourseEnrollment> Enrollments => _enrollments.AsReadOnly();

    public static User Create(Guid id, Email email, string displayName)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("User id must be provided.", nameof(id));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        return new User(id, email, displayName.Trim());
    }

    public void UpdateDisplayName(string displayName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        DisplayName = displayName.Trim();
        Touch();
    }

    public CourseEnrollment Enroll(Course course)
    {
        ArgumentNullException.ThrowIfNull(course);

        if (_enrollments.Any(e => e.CourseId == course.Id))
        {
            return _enrollments.Single(e => e.CourseId == course.Id);
        }

        var enrollment = CourseEnrollment.Create(this, course);
        _enrollments.Add(enrollment);
        return enrollment;
    }
}
