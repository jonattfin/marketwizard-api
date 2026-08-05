using MediatR;

namespace MarketWizard.Contracts.CQRS;

public interface ICommand<out TResponse> : IRequest<TResponse>
{
}