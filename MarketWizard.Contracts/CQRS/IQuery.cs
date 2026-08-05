using MediatR;

namespace MarketWizard.Contracts.CQRS;

public interface IQuery<out TResponse> : IRequest<TResponse>
{
}