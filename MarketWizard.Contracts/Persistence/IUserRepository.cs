using DomainUser = MarketWizard.Contracts.Domain.User;
using PersistenceUser = MarketWizard.Contracts.Persistence.Entities.User;

namespace MarketWizard.Contracts.Persistence;

public interface IUserRepository : IGenericRepository<DomainUser, PersistenceUser>
{
    
}