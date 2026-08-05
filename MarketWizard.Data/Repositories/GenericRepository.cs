using Mapster;
using MarketWizard.Contracts.Domain.Common;
using MarketWizard.Contracts.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MarketWizard.Data.Repositories;

public class GenericRepository<TDomainEntity, TPersistenceEntity>(MarketWizardContext context)
    : IGenericRepository<TDomainEntity, TPersistenceEntity> where TDomainEntity : BaseEntity, new() where TPersistenceEntity : Contracts.Persistence.Entities.Common.BaseEntity
{
    protected readonly DbSet<TPersistenceEntity> DbSet = context.Set<TPersistenceEntity>();

    public virtual IQueryable<TDomainEntity> Get(CancellationToken cancellationToken = default)
    {
        return DbSet.Adapt<IQueryable<TDomainEntity>>();
    }

    public virtual async Task<TDomainEntity?> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await DbSet.AsNoTracking()
            .FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
        
        return result.Adapt<TDomainEntity>();
    }

    public virtual async Task Insert(TDomainEntity entity, CancellationToken cancellationToken = default)
    {
        var mappedEntity = entity.Adapt<TPersistenceEntity>();
        await DbSet.AddAsync(mappedEntity, cancellationToken);
    }

    public virtual async Task Delete(Guid id, CancellationToken cancellationToken = default)
    {
        var entityToDelete = await GetById(id, cancellationToken);
        if (entityToDelete != null)
            Delete(entityToDelete);
    }

    public virtual void Delete(TDomainEntity entityToDelete)
    {
        var mappedEntity = entityToDelete.Adapt<TPersistenceEntity>();
        
        if (context.Entry(entityToDelete).State == EntityState.Detached)
        {
            DbSet.Attach(mappedEntity);
        }

        DbSet.Remove(mappedEntity);
    }

    public virtual void Update(TDomainEntity entityToUpdate)
    {
        var mappedEntity = entityToUpdate.Adapt<TPersistenceEntity>();
        
        DbSet.Attach(mappedEntity);
        context.Entry(mappedEntity).State = EntityState.Modified;
    }
}