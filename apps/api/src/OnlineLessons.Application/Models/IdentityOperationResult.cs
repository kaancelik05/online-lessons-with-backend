namespace OnlineLessons.Application.Models;

public sealed record IdentityOperationResult(bool Succeeded, Guid? UserId, IReadOnlyCollection<string> Errors, IReadOnlyCollection<string> Roles)
{
    public static IdentityOperationResult Success(Guid userId, IEnumerable<string>? roles = null)
    {
        return new IdentityOperationResult(true, userId, Array.Empty<string>(), roles?.ToArray() ?? Array.Empty<string>());
    }

    public static IdentityOperationResult Failure(IEnumerable<string> errors)
    {
        return new IdentityOperationResult(false, null, errors.ToArray(), Array.Empty<string>());
    }
}
