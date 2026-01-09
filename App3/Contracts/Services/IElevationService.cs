namespace App3.Contracts.Services;

public interface IElevationService
{
    void EnsureSingleInstance();
    bool EnsureRunningAsAdministrator();
}
