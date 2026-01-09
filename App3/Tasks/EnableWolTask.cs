using App3.Helpers;

namespace App3.Tasks;

public class EnableWolTask
{   
    public async Task<PowerShellResult> RunAsync(string wolarg)
    {
        var comandCheckDC = wolarg;
        PowerShellResult resultCheckDC = await PowerShellHelper.RunCCTKCommandAsync(comandCheckDC);
        
        resultCheckDC.Output = resultCheckDC.Output.Trim();
        if (resultCheckDC.ExitCode != 0)
        {
            resultCheckDC.Output = "Error. WOL Not supported."; 
        }
        else 
        {
            resultCheckDC.Output = "Wake On LAN enabled";
        }           
            return resultCheckDC;
    }


}