

using MarketWizard.Contracts.Domain.Common;

namespace MarketWizard.Contracts.Domain;

public class User : BaseEntity
{
    public string Name { get; set; }

    public string Email { get; set; }
    
    public Persistence.Entities.Tenant Tenant { get; set; }
}