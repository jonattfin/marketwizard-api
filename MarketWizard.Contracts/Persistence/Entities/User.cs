using MarketWizard.Contracts.Persistence.Entities.Common;

namespace MarketWizard.Contracts.Persistence.Entities;

public class User : BaseEntity
{
    public string Name { get; set; }

    public string Email { get; set; }
    
    public Tenant Tenant { get; set; }
}