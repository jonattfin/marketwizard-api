
using MarketWizard.Contracts.Domain.Common;

namespace MarketWizard.Contracts.Domain;

public class Tenant : BaseEntity
{
    public string Name { get; set; }

    public string Email { get; set; }
    
    public ICollection<Persistence.Entities.User> Users { get; set; } = new List<Persistence.Entities.User>();
}