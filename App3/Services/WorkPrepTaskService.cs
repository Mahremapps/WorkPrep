using System.Security;
using App3.Helpers;
using App3.Models;
using App3.Tasks;

namespace App3.Services;

public class WorkPrepTaskService : IWorkPrepTaskService
{
    private readonly ReportTask _reportTask = new();
    private readonly EnableWolTask _enableWolTask = new();
    private readonly AddAssetTask _addAssetTask = new();
    private readonly ResetAssetTask _resetAssetTask = new();
    private readonly GetTpmStatusTask _getTpmStatusTask = new();
    private readonly GetBIOSModeTask _getBiosModeTask = new();
    private readonly GetSleepSettingTask _getSleepSettingTask = new();
    private readonly DeleteAdminTask _deleteAdminTask = new();
    private readonly AddTechTask _addTechTask = new();
    private readonly AddUserTask _addUserTask = new();
    private readonly UntickIPv6Task _untickIPv6Task = new();
    private readonly SetTRLTask _setTrlTask = new();
    private readonly InstallECTask _installEcTask = new();
    private readonly CheckAppsTask _checkAppsTask = new();

    public Task<ReportResult> RunReportAsync(List<TaskItem> tasks, SystemInfoItem systemInfo)
    {
        return _reportTask.RunAsync(tasks, systemInfo);
    }

    public Task<PowerShellResult> AddAssetAsync(string assetTag)
    {
        return _addAssetTask.RunAsync(assetTag);
    }

    public Task<PowerShellResult> ResetAssetAsync()
    {
        return _resetAssetTask.RunAsync("--asset=");
    }

    public Task<PowerShellResult> EnableWolAsync()
    {
        return _enableWolTask.RunAsync("--wakeonlan=lanonly --deepsleepctrl=disable");
    }

    public Task<PowerShellResult> GetTpmStatusAsync()
    {
        return _getTpmStatusTask.RunAsync();
    }

    public Task<PowerShellResult> GetBiosModeAsync()
    {
        return _getBiosModeTask.RunAsync();
    }

    public Task<PowerShellResult> GetSleepSettingAsync()
    {
        return _getSleepSettingTask.RunAsync();
    }

    public Task<PowerShellResult> DeleteAdminAsync()
    {
        return _deleteAdminTask.RunAsync();
    }

    public Task<PowerShellResult> AddTechAsync()
    {
        return _addTechTask.RunAsync();
    }

    public Task<PowerShellResult> AddUserAsync(string[] usernames)
    {
        return _addUserTask.RunAsync(usernames);
    }

    public Task<PowerShellResult> UntickIPv6Async()
    {
        return _untickIPv6Task.RunAsync();
    }

    public Task<PowerShellResult> SetTrlAsync()
    {
        return _setTrlTask.RunAsync();
    }

    public Task<PowerShellResult> InstallEcAsync(string networkFilePath, string domain, string username, SecureString password)
    {
        return _installEcTask.RunAsync(networkFilePath, domain, username, password);
    }

    public Task<PowerShellResult> CheckAppsAsync()
    {
        return _checkAppsTask.RunAsync();
    }
}
