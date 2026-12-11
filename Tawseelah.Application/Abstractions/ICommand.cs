using MediatR;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Abstractions;

// This means: "I am a MediatR request, and I will always return a Result object."
public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
}

// A version for commands that don't return data (just success/fail)
public interface ICommand : IRequest<Result>
{
}