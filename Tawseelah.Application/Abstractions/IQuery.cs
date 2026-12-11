using MediatR;
using Tawseelah.Domain.Shared;
namespace Tawseelah.Application.Abstractions;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}