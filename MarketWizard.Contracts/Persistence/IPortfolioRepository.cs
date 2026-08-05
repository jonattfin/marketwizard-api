using TDomainPortfolio = MarketWizard.Contracts.Domain.Portfolio;
using TPersistencePortfolio = MarketWizard.Contracts.Persistence.Entities.Portfolio;

namespace MarketWizard.Contracts.Persistence;

public interface IPortfolioRepository : IGenericRepository<TDomainPortfolio, TPersistencePortfolio>
{
    public IQueryable<TDomainPortfolio> GetAllWithRelatedEntities(CancellationToken cancellationToken = default);
    
    public Task<TDomainPortfolio?> GetByIdWithRelatedEntities(object id, CancellationToken cancellationToken = default);
}