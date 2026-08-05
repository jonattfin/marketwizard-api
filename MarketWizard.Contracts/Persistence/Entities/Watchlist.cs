using MarketWizard.Contracts.Persistence.Entities.Common;

namespace MarketWizard.Contracts.Persistence.Entities;

public class Watchlist : BaseEntity, IUserScopedEntity
{
    public Guid Id { get; set; }
    
    public User User { get; set; }
    
    public Guid UserId { get; set; }

    public string Name { get; set; } = string.Empty;
    
    public ICollection<Contracts.Domain.Asset> Assets { get; set; } = new List<Contracts.Domain.Asset>();
}