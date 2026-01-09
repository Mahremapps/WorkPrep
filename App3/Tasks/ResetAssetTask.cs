using App3.Helpers;
using Microsoft.UI.Xaml.Controls;

namespace App3.Tasks;

public class ResetAssetTask
{
    public async Task<PowerShellResult> RunAsync(string wolarg)
    {

        var comandCheckDC = wolarg;
        PowerShellResult resultCheckDC = await PowerShellHelper.RunCCTKCommandAsync(comandCheckDC);
        
        resultCheckDC.Output = resultCheckDC.Output.Trim();
        if (resultCheckDC.ExitCode == 0)            
        {
            resultCheckDC.Output = "Asset Tag cleared";
        }
            return resultCheckDC;
    }


}