using MarketWizard.Contracts.Domain.Common;

namespace MarketWizard.Contracts.Domain;

public class AssetPriceHistory : BaseEntity
{
    public Asset Asset { get; set; }
    
    public Guid AssetId { get; set; }
    
    public double Price { get; set; }
    
    public DateTime Date { get; set; }
}