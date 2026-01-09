using System.Security;
using App3.Helpers;
using App3.Models;

namespace App3.Services;

public interface IWorkPrepTaskService
{
    Task<ReportResult> RunReportAsync(List<TaskItem> tasks, SystemInfoItem systemInfo);
    Task<PowerShellResult> AddAssetAsync(string assetTag);
    Task<PowerShellResult> ResetAssetAsync();
    Task<PowerShellResult> EnableWolAsync();
    Task<PowerShellResult> GetTpmStatusAsync();
    Task<PowerShellResult> GetBiosModeAsync();
    Task<PowerShellResult> GetSleepSettingAsync();
    Task<PowerShellResult> DeleteAdminAsync();
    Task<PowerShellResult> AddTechAsync();
    Task<PowerShellResult> AddUserAsync(string[] usernames);
    Task<PowerShellResult> UntickIPv6Async();
    Task<PowerShellResult> SetTrlAsync();
    Task<PowerShellResult> InstallEcAsync(string networkFilePath, string domain, string username, SecureString password);
    Task<PowerShellResult> CheckAppsAsync();
}
