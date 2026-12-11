using MediatR;
using Tawseelah.Domain.Shared;

namespace Tawseelah.Application.Abstractions;

// For commands that return no data (like AcceptRide)
public interface ICommandHandler<TCommand> : IRequestHandler<TCommand, Result>
    where TCommand : ICommand
{
}

// For commands that return data (like RequestRide returning a Guid)
public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>>
    where TCommand : ICommand<TResponse>
{
}