using MediatR;

namespace OnlineLessons.Application.Features.Auth.Commands.RegisterUser;

public sealed record RegisterUserCommand(string Email, string Password, string DisplayName) : IRequest<AuthResponse>;
