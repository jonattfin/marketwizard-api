using MarketWizard.Contracts.Domain;

namespace MarketWizard.Contracts.Persistence;

public interface IAssetRepository: IGenericRepository<Asset, MarketWizard.Contracts.Persistence.Entities.Asset>
{
    
}