using App3.Helpers;

namespace App3.Tasks;

public class SetTRLTask
{
    public async Task<PowerShellResult> RunAsync()
    {
        var command = "Set-TimeZone -Id 'West Asia Standard Time';Set-WinHomeLocation -GeoID 238"; // Set timezone and region command
        return await PowerShellHelper.RunPowerShellCommandAsync(command);
    }
}