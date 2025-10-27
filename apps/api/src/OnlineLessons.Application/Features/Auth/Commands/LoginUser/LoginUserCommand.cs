using MediatR;

namespace OnlineLessons.Application.Features.Auth.Commands.LoginUser;

public sealed record LoginUserCommand(string Email, string Password) : IRequest<AuthResponse>;
