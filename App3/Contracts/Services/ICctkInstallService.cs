using System.Threading.Tasks;

namespace App3.Contracts.Services;

public interface ICctkInstallService
{
    Task InstallIfMissingAsync();
}
