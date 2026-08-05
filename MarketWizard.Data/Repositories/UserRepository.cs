using MarketWizard.Contracts.Persistence;
using DomainUser = MarketWizard.Contracts.Domain.User;
using PersistenceUser = MarketWizard.Contracts.Persistence.Entities.User;

namespace MarketWizard.Data.Repositories;

public class UserRepository(MarketWizardContext context) : GenericRepository<DomainUser, PersistenceUser>(context), IUserRepository
{
    
}