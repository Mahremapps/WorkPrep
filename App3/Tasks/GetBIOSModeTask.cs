using App3.Helpers;

namespace App3.Tasks;

public class GetBIOSModeTask
{
    public async Task<PowerShellResult> RunAsync()
    {
        return await PowerShellHelper.RunPowerShellCommandAsync("(Get-Disk | Where-Object {$_.IsSystem -eq $true}).PartitionStyle");
    }
}