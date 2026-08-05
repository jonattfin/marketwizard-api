namespace MarketWizard.Contracts.Domain.Common;

public interface IUserScopedEntity
{
    Guid UserId { get; set; }
    
    User User { get; set; }
}