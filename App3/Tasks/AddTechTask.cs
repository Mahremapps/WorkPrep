using App3.Helpers;

namespace App3.Tasks;

public class AddTechTask
{
    public async Task<PowerShellResult> RunAsync()
    {
        PowerShellResult result2vm = new PowerShellResult
        {
            Output = "",
            Error = "",
            ExitCode = 0
        };
        ////
        var comandCheckDC = "Test-ComputerSecureChannel";
        PowerShellResult resultCheckDC = await PowerShellHelper.RunPowerShellCommandAsync(comandCheckDC);
        
        resultCheckDC.Output = resultCheckDC.Output.Trim();
        if (resultCheckDC.Output == "False")
        {
            return resultCheckDC;
        } 
        var userNames = "technusername1,techusername2";
        
        var grupName1 = "Remote Desktop Users";
        var grupName2 = "Administrators";
        
        var comandAGT1 = $"Add-LocalGroupMember -Group \"'{grupName1}'\" -Member {userNames}";
        PowerShellResult resultAG1 = await PowerShellHelper.RunPowerShellCommandAsync(comandAGT1,"AddTech");
        var comandAGT2 = $"Add-LocalGroupMember -Group \"'{grupName2}'\" -Member \"{userNames}\"";
        PowerShellResult resultAG2 = await PowerShellHelper.RunPowerShellCommandAsync(comandAGT2, "AddTech");

        return result2vm;
        ///

    }
}
