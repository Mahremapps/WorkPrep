using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Text;
using App3.Helpers;

namespace App3.Tasks;

public class UntickIPv6Task
{
    public async Task<PowerShellResult> RunAsync()
    {
        try
        {
            NetworkInterface[] interfaces = NetworkInterface.GetAllNetworkInterfaces();
            string command;
            PowerShellResult psResult;
            StringBuilder combinedOutput = new StringBuilder();
            StringBuilder combinedErrors = new StringBuilder();
            var combinedExitCode = 0;

            Debug.WriteLine(interfaces);
            foreach (NetworkInterface listface in interfaces)
            {
                if (listface.Name.Length <= 30 &&
                    (listface.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
                     listface.NetworkInterfaceType == NetworkInterfaceType.Wireless80211))
                {
                    try
                    {
                        Debug.WriteLine("----");
                        Debug.WriteLine($"Interface Name: {listface.Name}");

                        command = $"Disable-NetAdapterBinding -Name '{listface.Name}' -ComponentID 'ms_tcpip6'";
                        Debug.WriteLine(command);
                        Debug.WriteLine("----");

                        psResult = await PowerShellHelper.RunPowerShellCommandAsync(command);

                        combinedOutput.AppendLine($"Interface: {listface.Name}");
                        combinedOutput.AppendLine(psResult.Output);

                        if (psResult.ExitCode != 0 && !psResult.Error.Contains("No matching"))
                        {
                            combinedErrors.AppendLine($"Interface: {listface.Name} - Error: {psResult.Error}");
                            combinedExitCode = -1; // Indicate at least one error
                        }
                    }
                    catch (Exception interfaceEx)
                    {
                        combinedErrors.AppendLine($"Error processing interface {listface.Name}: {interfaceEx.Message}");
                        combinedExitCode = -1;
                        Debug.WriteLine($"Error processing interface {listface.Name}: {interfaceEx.Message}");
                    }
                }
            }

            PowerShellResult finalResult = new PowerShellResult();
            finalResult.Output = combinedOutput.ToString();
            finalResult.Error = combinedErrors.ToString();
            finalResult.ExitCode = combinedExitCode;

            return finalResult;
        }
        catch (NetworkInformationException netEx)
        {
            Debug.WriteLine($"Network information error: {netEx.Message}");
            PowerShellResult errorResult = new PowerShellResult();
            errorResult.Error = $"Network information error: {netEx.Message}";
            errorResult.ExitCode = -1;
            return errorResult;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"General error disabling IPv6: {ex.Message}");
            PowerShellResult errorResult = new PowerShellResult();
            errorResult.Error = $"General error disabling IPv6: {ex.Message}";
            errorResult.ExitCode = -1;
            return errorResult;
        }
    }
}