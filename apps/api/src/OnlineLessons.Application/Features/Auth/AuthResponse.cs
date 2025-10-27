namespace OnlineLessons.Application.Features.Auth;

public sealed record AuthResponse(Guid UserId, string Email, string DisplayName, string AccessToken);
