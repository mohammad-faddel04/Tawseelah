using FluentValidation;
using MediatR;

namespace Tawseelah.Application.Abstractions;

// This intercepts EVERY command that goes through MediatR
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    // A list of all the FluentValidation rules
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
        // 1. If this command doesn't have a validator file, just skip and go to the handler
        if (!_validators.Any())
        {
            return await next();
        }

        // 2. Put the command (the cardboard box) on the inspection table
        var context = new ValidationContext<TRequest>(request);

        // 3. Run every single rule we wrote in our Validator class
        // FIX APPLIED HERE: Changed from concurrent ValidateAsync to sequential Validate
        var validationResults = _validators
            .Select(v => v.Validate(context))
            .ToList();

        // 4. Gather up all the red flags (errors) that failed the rules
        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        // 5. If there is even ONE error, throw it away! Do NOT go to the handler.
        if (failures.Count != 0)
        {
            throw new ValidationException(failures);
        }

        // 6. The data is perfectly clean. Open the door and pass it to the Handler.
        return await next();
    }
}