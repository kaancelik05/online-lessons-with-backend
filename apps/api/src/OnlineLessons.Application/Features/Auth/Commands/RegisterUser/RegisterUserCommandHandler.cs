using FluentValidation;
using FluentValidation.Results;
using System.Linq;
using MediatR;
using OnlineLessons.Application.Abstractions;
using OnlineLessons.Application.Features.Auth;
using OnlineLessons.Domain.Entities;
using OnlineLessons.Domain.ValueObjects;

namespace OnlineLessons.Application.Features.Auth.Commands.RegisterUser;

public sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthResponse>
{
    private readonly IIdentityService _identityService;
    private readonly IApplicationDbContext _dbContext;

    public RegisterUserCommandHandler(IIdentityService identityService, IApplicationDbContext dbContext)
    {
        _identityService = identityService;
        _dbContext = dbContext;
    }

    public async Task<AuthResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var identityResult = await _identityService.RegisterUserAsync(request.Email, request.Password, request.DisplayName, cancellationToken).ConfigureAwait(false);

        if (!identityResult.Succeeded || identityResult.UserId is null)
        {
            throw new ValidationException(identityResult.Errors.Select(error => new ValidationFailure(nameof(RegisterUserCommand), error)));
        }

        var domainUser = User.Create(identityResult.UserId.Value, Email.Create(request.Email), request.DisplayName);

        await _dbContext.AddAsync(domainUser, cancellationToken).ConfigureAwait(false);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var accessToken = await _identityService.GenerateAccessTokenAsync(domainUser.Id, domainUser.Email.Value, identityResult.Roles, cancellationToken).ConfigureAwait(false);

        return new AuthResponse(domainUser.Id, domainUser.Email.Value, domainUser.DisplayName, accessToken);
    }
}
