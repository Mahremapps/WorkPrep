using App3.Helpers;

namespace App3.Tasks;

public class ResetTask
{
    public async Task RunAsync()
    {
        var command = "Set-TimeZone -Id 'West Asia Standard Time';Set-WinHomeLocation -GeoID 238"; // Set timezone and region command
        await PowerShellHelper.RunPowerShellCommandAsync(command);
    }
}