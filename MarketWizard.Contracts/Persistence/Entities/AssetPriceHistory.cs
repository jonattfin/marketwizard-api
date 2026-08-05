using MarketWizard.Contracts.Persistence.Entities.Common;

namespace MarketWizard.Contracts.Persistence.Entities;

public class AssetPriceHistory : BaseEntity
{
    public Contracts.Domain.Asset Asset { get; set; }
    
    public Guid AssetId { get; set; }
    
    public double Price { get; set; }
    
    public DateTime Date { get; set; }
}