using App3.Helpers;

namespace App3.Tasks;

public class GetTpmStatusTask
{
    public async Task<PowerShellResult> RunAsync()
    {
        return await PowerShellHelper.RunPowerShellCommandAsync("Get-Tpm | Select-Object -ExpandProperty TpmReady");
    }
}