using MarketWizard.Contracts.Domain.Common;

namespace MarketWizard.Contracts.Persistence;

public interface IGenericRepository<TDomainEntity, TPersistenceEntity> where TDomainEntity : BaseEntity, new()
    where TPersistenceEntity : MarketWizard.Contracts.Persistence.Entities.Common.BaseEntity
{
    IQueryable<TDomainEntity> Get(CancellationToken cancellationToken = default);

    Task<TDomainEntity?> GetById(Guid id, CancellationToken cancellationToken = default);

    Task Insert(TDomainEntity entity, CancellationToken cancellationToken = default);

    Task Delete(Guid id, CancellationToken cancellationToken = default);

    void Delete(TDomainEntity entityToDelete);

    void Update(TDomainEntity entityToUpdate);
}