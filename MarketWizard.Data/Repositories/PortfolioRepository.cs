using Mapster;
using MarketWizard.Contracts.Events;
using MarketWizard.Contracts.Persistence;
using MassTransit;
using Microsoft.EntityFrameworkCore;

using TDomainPortfolio = MarketWizard.Contracts.Domain.Portfolio;
using TPersistencePortfolio = MarketWizard.Contracts.Persistence.Entities.Portfolio;

namespace MarketWizard.Data.Repositories;

public class PortfolioRepository(MarketWizardContext context, IPublishEndpoint publishEndpoint)
    : GenericRepository<TDomainPortfolio, TPersistencePortfolio>(context), IPortfolioRepository
{
    public override async Task Insert(TDomainPortfolio entity, CancellationToken cancellationToken = default)
    {
        await base.Insert(entity, cancellationToken);

        await publishEndpoint.Publish(
            new EntityEvent()
            {
                Id = entity.Id,
                EventType = EntityEventType.Portfolio,
                Status = EntityEventStatus.Created
            }, cancellationToken);
    }

    public override async Task Delete(Guid id, CancellationToken cancellationToken = default)
    {
        await base.Delete(id, cancellationToken);

        await publishEndpoint.Publish(
            new EntityEvent()
            {
                Id = id,
                EventType = EntityEventType.Portfolio,
                Status = EntityEventStatus.Deleted
            }, cancellationToken);
    }

    public IQueryable<TDomainPortfolio> GetAllWithRelatedEntities(CancellationToken cancellationToken = default)
    {
        var result = DbSet
            .Include(p => p.PortfolioAssets)
            .ThenInclude(pa => pa.Asset)
            .ThenInclude(pa => pa.PriceHistories);

        return result.Adapt<IQueryable<TDomainPortfolio>>();
    }

    public async Task<TDomainPortfolio?> GetByIdWithRelatedEntities(object id, CancellationToken cancellationToken = default)
    {
        var result = await DbSet
            .Include(p => p.PortfolioAssets)
            .ThenInclude(pa => pa.Asset)
            .ThenInclude(pa => pa.PriceHistories)
            .FirstOrDefaultAsync(p => p.Id == (Guid)id, cancellationToken);
        
        return result.Adapt<TDomainPortfolio>();
    }
}