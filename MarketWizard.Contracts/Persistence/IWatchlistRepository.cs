using MarketWizard.Contracts.Persistence;
using DomainWatchlist = MarketWizard.Contracts.Domain.Watchlist;
using DomainAsset = MarketWizard.Contracts.Domain.Asset;
using PersistenceWatchlist = MarketWizard.Contracts.Persistence.Entities.Watchlist;

public interface IWatchlistRepository : IGenericRepository<DomainWatchlist, PersistenceWatchlist>
{
    Task<DomainWatchlist?> GetByIdWithAssets(Guid watchlistId, CancellationToken cancellationToken);
    
    Task<IEnumerable<DomainWatchlist>> GetAllWithAssets(Guid userId, CancellationToken cancellationToken);
    
    Task<IEnumerable<DomainWatchlist>> GetAllForUser(Guid userId, CancellationToken cancellationToken);
    
    Task<IEnumerable<DomainAsset>> GetAllWithPriceHistories(Guid userId, Guid watchlistId, CancellationToken cancellationToken);
}