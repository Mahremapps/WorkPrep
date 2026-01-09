using System.Diagnostics;
using System.Text.Json;
using App3.Helpers;
using Microsoft.UI.Dispatching;



namespace App3.Services;

public class SystemInfoService
{
    public string PCName { get; private set; } = "N/A";
    public string PCModel { get; private set; } = "N/A";
    public string SerialNumber { get; private set; } = "N/A";
    public string CPU { get; private set; } = "N/A";
    public string RAM { get; private set; } = "N/A";
    public string SSD { get; private set; } = "N/A";
    public string OSVersion { get; private set; } = "N/A";
    public string Asset { get; private set; } = "N/A";

    public SystemInfoData Data { get; private set; } = new SystemInfoData();
    public event EventHandler DataLoaded;
    private readonly DispatcherQueue _dispatcherQueue;

    public SystemInfoService(DispatcherQueue dispatcherQueue)
    {
        _dispatcherQueue = dispatcherQueue;
        LoadSystemInfoAsync();
    }

    private async Task LoadSystemInfoAsync()
    {
        try
        {
            await Task.Run(() =>
            {
                string script = @"
                    $SystemInfo = @{
                        PCName = $env:COMPUTERNAME
                        OSVersion = (Get-WmiObject Win32_OperatingSystem).Caption
                        MediaType = (Get-PhysicalDisk | Select-Object -ExpandProperty MediaType)
                        Model = (Get-WmiObject Win32_ComputerSystem).Model
                        SerialNumber = (Get-WmiObject Win32_ComputerSystem).SerialNumber
                        CPU = (Get-WmiObject Win32_Processor).Name
                        RAM = ((Get-WmiObject Win32_PhysicalMemory | Measure-Object -Property Capacity -Sum).Sum / 1GB).ToString() + ' GB'
                        SSDModel = (Get-PhysicalDisk | Where-Object {$_.MediaType -eq 'SSD'} | Select-Object -ExpandProperty Model)
                        SSDSize = ((Get-PhysicalDisk | Where-Object {$_.MediaType -eq 'SSD'} | Select-Object -ExpandProperty Size) / 1GB).ToString() + ' GB'
                    }

                    $SystemInfo | ConvertTo-Json
                ";

                string json = ExecutePowerShellCommand(script);
                string assetres = ExecuteCCTKCommand("--asset");

                if (!string.IsNullOrEmpty(json))
                {
                    var systemInfo = JsonSerializer.Deserialize<SystemInfoModel>(json);
                    _dispatcherQueue.TryEnqueue(() =>
                    {
                        Data.PCName = systemInfo.PCName;
                        Data.OSVersion = systemInfo.OSVersion;
                        Data.SSD = $"Model: {systemInfo.SSDModel}, Size: {systemInfo.SSDSize}";
                        Data.PCModel = systemInfo.Model;
                        Data.SerialNumber = systemInfo.SerialNumber;
                        Data.CPU = systemInfo.CPU;
                        Data.RAM = systemInfo.RAM;
                        Data.Asset = assetres;
                        DataLoaded?.Invoke(this, EventArgs.Empty);
                    });
                }
            });
        }
        catch (Exception ex)
        {
            _dispatcherQueue.TryEnqueue(() =>
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
            });
        }
    }

    private string ExecutePowerShellCommand(string script)
    {
        using (Process process = new Process())
        {
            process.StartInfo.FileName = "powershell.exe";
            process.StartInfo.Arguments = $"-Command \"{script}\"";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.CreateNoWindow = true;

            process.Start();

            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();

            process.WaitForExit();

            if (!string.IsNullOrEmpty(error))
            {
                System.Diagnostics.Debug.WriteLine($"PowerShell Error: {error}");
            }
            return output.Trim();
        }
    }

    private string ExecuteCCTKCommand(string assetcommand)
    {
        PowerShellResult resultasset = new PowerShellResult();
        try
        {
            //
            string cctkFolder = Path.Combine(Windows.Storage.ApplicationData.Current.LocalCacheFolder.Path, "Local", "WorkPrep", "CCTK");
            //
            string exePath = Path.Combine(cctkFolder, "cctk.exe");

            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe", // Or "pwsh.exe for modern"
                Arguments = $"-Command & \"{exePath}\" \"{assetcommand}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            var process = Process.Start(psi);

            resultasset.Output = process.StandardOutput.ReadToEnd();
            resultasset.Error = process.StandardError.ReadToEnd();

            process.WaitForExit();

            resultasset.ExitCode = process.ExitCode;
        }
        catch (Exception ex)
        {
            resultasset.Error = $"Exception: {ex.Message}";
            resultasset.ExitCode = -1; // Indicate an exception occurred
        }

        return resultasset.Output.Trim();
    }
//

public class SystemInfoModel
    {
        public string PCName
        {
            get; set;
        }
        public string OSVersion
        {
            get; set;
        }
        public string MediaType
        {
            get; set;
        }
        public string Model
        {
            get; set;
        }
        public string SerialNumber
        {
            get; set;
        }
        public string CPU
        {
            get; set;
        }
        public string RAM
        {
            get; set;
        }
        public string SSDModel
        {
            get; set;
        }
        public string SSDSize
        {
            get; set;
        }
        public string Asset
        {
            get; set;
        }
    }
}