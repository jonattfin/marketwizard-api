using MarketWizard.Contracts.Persistence;
using TDomainUser = MarketWizard.Contracts.Domain.User;
using TPersistenceUser = MarketWizard.Contracts.Persistence.Entities.User;

namespace MarketWizard.Data.Repositories;

public class UserRepository(MarketWizardContext context) : GenericRepository<TDomainUser, TPersistenceUser>(context), IUserRepository
{
    
}