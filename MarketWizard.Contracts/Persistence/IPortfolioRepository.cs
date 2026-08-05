using DomainPortfolio = MarketWizard.Contracts.Domain.Portfolio;
using PersistencePortfolio = MarketWizard.Contracts.Persistence.Entities.Portfolio;

namespace MarketWizard.Contracts.Persistence;

public interface IPortfolioRepository : IGenericRepository<DomainPortfolio, PersistencePortfolio>
{
    public IQueryable<DomainPortfolio> GetAllWithRelatedEntities(CancellationToken cancellationToken = default);
    
    public Task<DomainPortfolio?> GetByIdWithRelatedEntities(object id, CancellationToken cancellationToken = default);
}