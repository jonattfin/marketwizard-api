using MarketWizard.Contracts.Persistence;
using DomainAsset = MarketWizard.Contracts.Domain.Asset;
using PersistenceAsset = MarketWizard.Contracts.Persistence.Entities.Asset;

namespace MarketWizard.Data.Repositories;

public class AssetRepository(MarketWizardContext context)
    : GenericRepository<DomainAsset, PersistenceAsset>(context), IAssetRepository
{
}

