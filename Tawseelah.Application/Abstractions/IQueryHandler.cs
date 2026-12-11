using MediatR;
using Tawseelah.Domain.Shared;
namespace Tawseelah.Application.Abstractions;
public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>
{
}