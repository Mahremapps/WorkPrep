using App3.Helpers;
using Microsoft.UI.Xaml.Controls;

namespace App3.Tasks;

public class AddAssetTask
{
    
    public async Task<PowerShellResult> RunAsync(string assetarg)
    {

        ////
        var comandCheckDC = "--asset="+assetarg;
        PowerShellResult resultCheckDC = await PowerShellHelper.RunCCTKCommandAsync(comandCheckDC);
        async void ShowDebugMs()
        {
            var dialogg = new ContentDialog
            {
                Title = "Debugmode",
                Content = $"the{resultCheckDC.Error}the{resultCheckDC.ExitCode}the{resultCheckDC.Output}",
                CloseButtonText = "OK",
                XamlRoot = App.MainWindow.Content.XamlRoot
            };
            await dialogg.ShowAsync();
        }
        //ShowDebugMs();
        ////
        resultCheckDC.Output = resultCheckDC?.Output?.Trim();
        
        if (resultCheckDC?.ExitCode == 0)
        {
            resultCheckDC.Output = $"Asset Tag is set to {assetarg}";
        }                

            return resultCheckDC;
    }


}