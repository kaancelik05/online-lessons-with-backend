using OnlineLessons.Application.Models;

namespace OnlineLessons.Application.Abstractions;

public interface IIdentityService
{
    Task<IdentityOperationResult> RegisterUserAsync(string email, string password, string displayName, CancellationToken cancellationToken);

    Task<IdentityOperationResult> ValidateCredentialsAsync(string email, string password, CancellationToken cancellationToken);

    Task<string> GenerateAccessTokenAsync(Guid userId, string email, IEnumerable<string> roles, CancellationToken cancellationToken);
}
