using App3.Helpers;

namespace App3.Tasks;

public class GetSleepSettingTask
{
    public async Task<PowerShellResult> RunAsync()
    {
        return await PowerShellHelper.RunPowerShellCommandAsync("(powercfg /query SCHEME_CURRENT SUB_SLEEP HIBERNATEIDLE | Select-Object -Last 3)[0]");
    }
}