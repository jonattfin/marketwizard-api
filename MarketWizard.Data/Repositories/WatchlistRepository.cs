using Mapster;
using Microsoft.EntityFrameworkCore;

using DomainWatchlist = MarketWizard.Contracts.Domain.Watchlist;
using DomainAsset = MarketWizard.Contracts.Domain.Asset;
using PersistenceWatchlist = MarketWizard.Contracts.Persistence.Entities.Watchlist;

namespace MarketWizard.Data.Repositories;

public class WatchlistRepository(MarketWizardContext context)
    : GenericRepository<DomainWatchlist, PersistenceWatchlist>(context), IWatchlistRepository
{
    public async Task<IEnumerable<DomainWatchlist>> GetAllForUser(Guid userId, CancellationToken cancellationToken)
    {
        var result = await DbSet.Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        return result.Adapt<IEnumerable<DomainWatchlist>>();
    }

    public async Task<DomainWatchlist?> GetByIdWithAssets(Guid watchlistId, CancellationToken cancellationToken)
    {
        var result = await DbSet
            .Where(x => x.Id == watchlistId)
            .Include(watchlist => watchlist.Assets)
            .FirstOrDefaultAsync(cancellationToken);
        
        return result.Adapt<DomainWatchlist>();
    }

    public async Task<IEnumerable<DomainWatchlist>> GetAllWithAssets(Guid userId, CancellationToken cancellationToken)
    {
        var result = await DbSet
            .Where(x => x.UserId == userId)
            .Include(watchlist => watchlist.Assets).ToListAsync(cancellationToken);

        return result.Adapt<IEnumerable<DomainWatchlist>>();
    }

    public async Task<IEnumerable<DomainAsset>> GetAllWithPriceHistories(Guid userId, Guid watchlistId, CancellationToken cancellationToken)
    {
        var watchlist = await DbSet
            .Where(x => x.UserId == userId && x.Id == watchlistId)
            .Include(watchlist => watchlist.Assets)
            .FirstOrDefaultAsync(cancellationToken);

        return watchlist?.Assets.Adapt<IEnumerable<DomainAsset>>() ?? [];
    }
}