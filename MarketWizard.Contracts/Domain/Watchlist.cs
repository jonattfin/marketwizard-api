using MarketWizard.Contracts.Domain.Common;

namespace MarketWizard.Contracts.Domain;

public class Watchlist : BaseEntity, IUserScopedEntity
{
    public Guid Id { get; set; }
    
    public User User { get; set; }
    
    public Guid UserId { get; set; }

    public string Name { get; set; } = string.Empty;
    
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
}