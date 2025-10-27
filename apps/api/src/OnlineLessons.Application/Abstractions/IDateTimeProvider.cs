namespace OnlineLessons.Application.Abstractions;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
