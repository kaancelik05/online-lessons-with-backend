using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineLessons.Api.Contracts.Auth;
using OnlineLessons.Application.Features.Auth;
using OnlineLessons.Application.Features.Auth.Commands.LoginUser;
using OnlineLessons.Application.Features.Auth.Commands.RegisterUser;

namespace OnlineLessons.Api.Controllers;

public sealed class AuthController : ApiControllerBase
{
    private readonly ISender _sender;

    public AuthController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var response = await _sender
            .Send(new RegisterUserCommand(request.Email, request.Password, request.DisplayName), cancellationToken)
            .ConfigureAwait(false);

        return Ok(new AuthResponseDto(response.UserId, response.Email, response.DisplayName, response.AccessToken));
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var response = await _sender
            .Send(new LoginUserCommand(request.Email, request.Password), cancellationToken)
            .ConfigureAwait(false);

        return Ok(new AuthResponseDto(response.UserId, response.Email, response.DisplayName, response.AccessToken));
    }
}
