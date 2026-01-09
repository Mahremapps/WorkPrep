using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App3.Helpers;

namespace App3.Tasks
{
    public class CheckAppsTask
    {
        public async Task<PowerShellResult> RunAsync()
        {
            //string commandFP = "Get-Package -ProviderName msi | Where-Object {$_.Name -ilike '*Forggcepoint*'} | Select-Object Name | Format-List"; // for Forcepoint
            //string commandFC = "Get-Package -ProviderName msi | Where-Object {$_.Name -ilike '*Forticlient*'} | Select-Object Name | Format-List"; // for Forticlient
            //string commandFN = "Get-Package -ProviderName msi | Where-Object {$_.Name -ilike '*Fortinac*'} | Select-Object Name | Format-List"; // for FortiNAC
            //string commandSO = "Get-Package -ProviderName msi | Where-Object {$_.Name -ilike '*Sentinel*'} | Select-Object Name | Format-List"; // for SentinelOne

            //PowerShellResult commandFPResult = await PowerShellHelper.RunPowerShellCommandAsync(commandFP);
            //PowerShellResult commandFCResult = await PowerShellHelper.RunPowerShellCommandAsync(commandFC);
            //PowerShellResult commandFNResult = await PowerShellHelper.RunPowerShellCommandAsync(commandFN);
            //PowerShellResult commandSOResult = await PowerShellHelper.RunPowerShellCommandAsync(commandSO);

            //PowerShellResult result = new PowerShellResult();
            //result.Output = "";

            //if(commandFPResult.Output=="" || commandFPResult == null)
            //{
            //    result.Output += "ForcePoint,"; 
            //}

            //if(commandFCResult.Output == "" || commandFCResult == null)
            //{
            //    result.Output += "FortiClient,";
            //}

            //if (commandFNResult.Output == "" || commandFNResult == null)
            //{
            //    result.Output += "FortiNAC,";
            //}

            //if (commandSOResult.Output == "" || commandSOResult == null)
            //{
            //    result.Output += "SentinelOne,";
            //}


            //return result;

            //////////////////////////////////////////////////
            string command = "Get-Package -ProviderName msi | Select-Object Name";
            PowerShellResult allPackagesResult = await PowerShellHelper.RunPowerShellCommandAsync(command);

            PowerShellResult result = new PowerShellResult();
            result.Output = "";

            if (allPackagesResult.Output == null)
            {
                result.Output = "Error retrieving package list.";
                return result; // Or handle the error as needed
            }

            string[] installedPackages = allPackagesResult.Output.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

            List<string> missingApps = new List<string>();

            if (!installedPackages.Any(p => p.Contains("Forcepoint", StringComparison.OrdinalIgnoreCase)))
            {
                missingApps.Add("ForcePoint");
            }

            if (!installedPackages.Any(p => p.Contains("Forticlient", StringComparison.OrdinalIgnoreCase)))
            {
                missingApps.Add("FortiClient");
            }

            if (!installedPackages.Any(p => p.Contains("Fortinac", StringComparison.OrdinalIgnoreCase)))
            {
                missingApps.Add("FortiNAC");
            }

            if (!installedPackages.Any(p => p.Contains("Sentinel", StringComparison.OrdinalIgnoreCase)))
            {
                missingApps.Add("SentinelOne");
            }

            result.Output = string.Join(", ", missingApps);

            return result;
        }
    }
}