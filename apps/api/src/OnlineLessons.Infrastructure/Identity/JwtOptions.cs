namespace OnlineLessons.Infrastructure.Identity;

public sealed class JwtOptions
{
    public string Issuer { get; init; } = "";
    public string Audience { get; init; } = "";
    public string Key { get; init; } = "";
    public int ExpiryMinutes { get; init; } = 60;
}
