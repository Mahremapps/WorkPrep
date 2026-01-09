using System.Threading.Tasks;

namespace App3.Contracts.Services;

public interface IStartupInitializationService
{
    Task InitializeAsync();
}
