using Mapster;
using MarketWizard.Contracts.CQRS;
using MarketWizard.Contracts.Domain;
using MarketWizard.Contracts.Persistence;
using MediatR;

namespace MarketWizard.Application.Features.Portfolios.AddPortfolio;

public record AddPortfolioCommand(AddPortfolioInputDto AddPortfolio) : ICommand<AddPortfolioOutputDto>;

public class AddPortfolioHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<AddPortfolioCommand, AddPortfolioOutputDto>
{
    public async Task<AddPortfolioOutputDto> Handle(AddPortfolioCommand request, CancellationToken cancellationToken)
    {
        var portfolioEntity = request.AddPortfolio.Adapt<Portfolio>();
        portfolioEntity.Id = Guid.NewGuid();

        await unitOfWork.PortfolioRepository.Insert(portfolioEntity, cancellationToken);
        await unitOfWork.Commit(cancellationToken);

        return new AddPortfolioOutputDto() { Id = portfolioEntity.Id };
    }
}