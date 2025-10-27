using FluentValidation;
using MediatR;

namespace OnlineLessons.Application.Common.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull, IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var failures = await Task
                .WhenAll(_validators.Select(validator => validator.ValidateAsync(context, cancellationToken)))
                .ConfigureAwait(false);

            var errors = failures
                .SelectMany(result => result.Errors)
                .Where(f => f is not null)
                .ToArray();

            if (errors.Length > 0)
            {
                throw new ValidationException(errors);
            }
        }

        return await next().ConfigureAwait(false);
    }
}
