using OnlineLessons.Application.Abstractions;

namespace OnlineLessons.Infrastructure.Services;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
