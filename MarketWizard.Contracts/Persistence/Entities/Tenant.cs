
using MarketWizard.Contracts.Persistence.Entities.Common;

namespace MarketWizard.Contracts.Persistence.Entities;

public class Tenant : BaseEntity
{
    public string Name { get; set; }

    public string Email { get; set; }
    
    public ICollection<User> Users { get; set; } = new List<User>();
}