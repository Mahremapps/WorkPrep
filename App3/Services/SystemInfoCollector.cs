using App3.Contracts.Services;
using App3.Helpers;
using App3.Models;
using System;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;

namespace App3.Services;

public class SystemInfoCollector : ISystemInfoCollector
{
    public async Task<SystemInfoItem?> CollectAsync()
    {
        string script = @"
                try {
                    $SerialNumber = (Get-CimInstance Win32_BIOS).SerialNumber
                    if ([string]::IsNullOrEmpty($SerialNumber)) {
                        $SerialNumber = (Get-CimInstance Win32_ComputerSystem).SerialNumber
                    }
                    if ([string]::IsNullOrEmpty($SerialNumber)) {
                        $SerialNumber = 'Serial Number Not Found'
                    }
                } catch {
                    $SerialNumber = 'Error Retrieving Serial Number'
                }
                try {
                    $DiskNumber = (Get-Partition -DriveLetter C).DiskNumber
                    $SSDModel = (Get-PhysicalDisk | Where-Object {$_.DeviceID -eq $DiskNumber -and $_.MediaType -eq 'SSD'} | Select-Object -ExpandProperty Model)
                    if ([string]::IsNullOrEmpty($SSDModel)) {
                        $SSDModel = 'SSD Not Found'
                    }
                } catch {
                    $SSDModel = 'Error Retrieving SSD Model'
                }
                try {
                    $SSDSize = ([int]((Get-PhysicalDisk | Where-Object {$_.DeviceID -eq $DiskNumber -and $_.MediaType -eq 'SSD'} | Select-Object -ExpandProperty Size) / 1GB)).ToString() + ' GB'
                    if ([string]::IsNullOrEmpty($SSDSize)) {
                        $SSDSize = 'SSD Size Not Found'
                    }
                } catch {
                    $SSDSize = 'Error Retrieving SSD Size'
                }
                $SystemInfo = @{
                    PCName = $env:COMPUTERNAME
                    OSVersion = (Get-CimInstance Win32_OperatingSystem).Caption
                    OSVersionNumber = (Get-CimInstance Win32_OperatingSystem).Version
                    PCManufacturer = (Get-CimInstance Win32_ComputerSystem).Manufacturer
                    PCDomain = (Get-CimInstance Win32_ComputerSystem).Domain
                    PCModel = (Get-CimInstance Win32_ComputerSystem).Model
                    SerialNumber = $SerialNumber
                    CPU = (Get-CimInstance Win32_Processor).Name
                    RAM = ((Get-CimInstance Win32_PhysicalMemory | Measure-Object -Property Capacity -Sum).Sum / 1GB).ToString() + ' GB'
                    SSDModel = $SSDModel
                    SSDSize = $SSDSize
                }
                $SystemInfo | ConvertTo-Json
            ";

        var powerShellResult = await PowerShellHelper.RunPowerShellCommandAsync(script);
        var assetPowerShellResult = await PowerShellHelper.RunCCTKCommandAsync("--asset");
        var assetOutput = assetPowerShellResult.Output?.Trim() ?? string.Empty;

        if (string.Equals(assetOutput, "Asset=", StringComparison.OrdinalIgnoreCase))
        {
            assetOutput = string.Empty;
        }
        else if (assetOutput.StartsWith("Asset=", StringComparison.OrdinalIgnoreCase))
        {
            assetOutput = assetOutput.Substring("Asset=".Length);
        }

        if (powerShellResult.ExitCode == 0 && assetOutput != null)
        {
            assetOutput = assetOutput.Trim();
        }

        if (powerShellResult.ExitCode == 0 && !string.IsNullOrEmpty(powerShellResult.Output))
        {
            try
            {
                var tempSystemInfo = JsonSerializer.Deserialize<SystemInfoItem>(powerShellResult.Output);

                if (tempSystemInfo == null)
                {
                    Debug.WriteLine("Deserialized SystemInfoItem was null.");
                    return null;
                }

                return new SystemInfoItem
                {
                    PCName = tempSystemInfo.PCName,
                    OSVersion = tempSystemInfo.OSVersion,
                    OSVersionNumber = tempSystemInfo.OSVersionNumber,
                    SSD = $"SSD Size: {tempSystemInfo.SSDSize}",
                    PCManufacturer = tempSystemInfo.PCManufacturer,
                    PCDomain = $"Domain: {tempSystemInfo.PCDomain}",
                    Asset = $"Asset Tag: {assetOutput}",
                    PCModel = $"{tempSystemInfo.PCManufacturer} {tempSystemInfo.PCModel}",
                    SerialNumber = $"S/N: {tempSystemInfo.SerialNumber}",
                    CPU = tempSystemInfo.CPU,
                    RAM = $"RAM: {tempSystemInfo.RAM}",
                    SSDModel = tempSystemInfo.SSDModel,
                    SSDSize = tempSystemInfo.SSDSize
                };
            }
            catch (JsonException ex)
            {
                Debug.WriteLine($"JSON deserialization error: {ex.Message}");
                Debug.WriteLine($"JSON string: {powerShellResult.Output}");
                return null;
            }
        }

        Debug.WriteLine($"PowerShell script error: {powerShellResult.Error}");
        Debug.WriteLine("PowerShell script returned null or empty JSON.");
        return null;
    }
}
