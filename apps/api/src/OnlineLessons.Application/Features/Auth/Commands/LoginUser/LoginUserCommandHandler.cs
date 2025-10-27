using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using OnlineLessons.Application.Abstractions;
using OnlineLessons.Application.Features.Auth;

namespace OnlineLessons.Application.Features.Auth.Commands.LoginUser;

public sealed class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthResponse>
{
    private readonly IIdentityService _identityService;
    private readonly IApplicationDbContext _dbContext;

    public LoginUserCommandHandler(IIdentityService identityService, IApplicationDbContext dbContext)
    {
        _identityService = identityService;
        _dbContext = dbContext;
    }

    public async Task<AuthResponse> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var identityResult = await _identityService.ValidateCredentialsAsync(request.Email, request.Password, cancellationToken).ConfigureAwait(false);

        if (!identityResult.Succeeded || identityResult.UserId is null)
        {
            throw new ValidationException(identityResult.Errors.Select(error => new ValidationFailure(nameof(LoginUserCommand), error)));
        }

        var user = await _dbContext.Learners
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == identityResult.UserId.Value, cancellationToken)
            .ConfigureAwait(false);

        if (user is null)
        {
            throw new ValidationException(new[] { new ValidationFailure(nameof(LoginUserCommand), "User profile could not be found.") });
        }

        var accessToken = await _identityService.GenerateAccessTokenAsync(user.Id, user.Email.Value, identityResult.Roles, cancellationToken).ConfigureAwait(false);

        return new AuthResponse(user.Id, user.Email.Value, user.DisplayName, accessToken);
    }
}
