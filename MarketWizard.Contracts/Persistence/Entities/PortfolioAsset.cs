
using MarketWizard.Contracts.Persistence.Entities.Common;

namespace MarketWizard.Contracts.Persistence.Entities;

public enum PortfolioOperationType
{
    Buy,
    Sell
}

public class PortfolioAsset : BaseEntity
{
    public Contracts.Domain.Asset Asset { get; set; }
    
    public Guid AssetId { get; set; }
    
    public PortfolioOperationType Type { get; set; }
    
    public double NumberOfShares { get; set; }
    
    public double PricePerShare { get; set; }
}