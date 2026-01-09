using System.Diagnostics;
using System.DirectoryServices.Protocols;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading.Tasks;
using App3.Helpers;
using DocumentFormat.OpenXml.Office2010.CustomUI;
using Microsoft.UI.Xaml.Controls;


namespace App3.Tasks
{
    public class AddUserTask
    {
        public async Task<PowerShellResult> RunAsync(string[] usernames)
        {
            string users = string.Join(",", usernames); // Efficient string concatenation

            PowerShellResult result2vm = new PowerShellResult
            {
                Output = "",
                Error = "",
                ExitCode = 0
            };

            ////
            var comandCheckDC = "Test-ComputerSecureChannel";
            PowerShellResult resultCheckDC = await PowerShellHelper.RunPowerShellCommandAsync(comandCheckDC);
            //async void ShowDebugMs()
            //{
            //    var dialogg = new ContentDialog
            //    {
            //        Title = "Debugmode",
            //        Content = $"the{resultCheckDC.Output}the{resultCheckDC.Error}the{resultCheckDC.ExitCode}",
            //        CloseButtonText = "OK",
            //        XamlRoot = App.MainWindow.Content.XamlRoot
            //    };
            //    await dialogg.ShowAsync();
            //}
            //ShowDebugMs();
            ////
            resultCheckDC.Output = resultCheckDC.Output.Trim();
            if (resultCheckDC.Output == "False")
            {
                return resultCheckDC;
            }
            //
            var grupName1 = "Remote Desktop Users";
            var grupName2 = "Network Configuration Operators";

            //
            //            

            var comandAGU1 = $"Add-LocalGroupMember -Group \"'{grupName1}'\" -Member {users}";
            PowerShellResult resultAGU1 = await PowerShellHelper.RunPowerShellCommandAsync(comandAGU1, "AddUser");
            var comandAGU2 = $"Add-LocalGroupMember -Group \"'{grupName2}'\" -Member \"{users}\"";
            PowerShellResult resultAGU2 = await PowerShellHelper.RunPowerShellCommandAsync(comandAGU2, "AddUser");

            return result2vm;
            //
        }

        
    }
}