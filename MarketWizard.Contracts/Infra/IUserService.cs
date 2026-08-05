
namespace MarketWizard.Contracts.Infra;

public interface IUserService
{
    Guid GetAuthenticatedUserId();
}