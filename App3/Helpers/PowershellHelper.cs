using System.Data.SqlTypes;
using System.Diagnostics;
using DocumentFormat.OpenXml.Vml;
using Microsoft.UI.Xaml.Controls;
using Path = System.IO.Path;

namespace App3.Helpers;

public class PowerShellResult
{
    public string? Output
    {
        get; set;
    }
    public string? Error
    {
        get; set;
    }
    public int ExitCode
    {
        get; set;
    }
}

public static class PowerShellHelper
{
    public static async Task<PowerShellResult> RunPowerShellCommandAsync(string command)
    {
        PowerShellResult result = new PowerShellResult();

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe", // Or "pwsh.exe for modern"
                Arguments = $"-Command \"{command}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            var process = Process.Start(psi);

            result.Output = await process.StandardOutput.ReadToEndAsync();
            result.Error = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            result.ExitCode = process.ExitCode;
        }
        catch (Exception ex)
        {
            result.Error = $"Exception: {ex.Message}";
            result.ExitCode = -1; // Indicate an exception occurred
        }

        return result;
    }

    //
    public static async Task<PowerShellResult> RunPowerShellCommandAsync(string command, string taskName)
    {
        PowerShellResult result = new PowerShellResult();

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe", // Or "pwsh.exe for modern"
                Arguments = $"-Command \"{command}\"",
                UseShellExecute = false,
                //RedirectStandardOutput = true,
                //RedirectStandardError = true,
                CreateNoWindow = true
            };

            var process = Process.Start(psi);

            //result.Output = await process.StandardOutput.ReadToEndAsync();
            //result.Error = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();
            result.Output = "";
            result.Error = "";
            result.ExitCode = process.ExitCode;
        }
        catch (Exception ex)
        {
            result.Error = $"Exception: {ex.Message}";
            result.ExitCode = -1; // Indicate an exception occurred
        }

        return result;
    }
    public static async Task<PowerShellResult> RunPowerShellCommandAsync(string command, string taskName, int number)
    {
        PowerShellResult result = new PowerShellResult();

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "cmd.exe", // Or "pwsh.exe for modern"
                Arguments = $"/c {command}",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            var process = Process.Start(psi);

            result.Output = await process.StandardOutput.ReadToEndAsync();
            result.Error = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            result.ExitCode = process.ExitCode;
        }
        catch (Exception ex)
        {
            result.Error = $"Exception: {ex.Message}";
            result.ExitCode = -1; // Indicate an exception occurred
        }

        return result;
    }

    //for cctk
    public static async Task<PowerShellResult> RunCCTKCommandAsync(string command)
    {
        PowerShellResult result = new PowerShellResult();

        try
        {
            //
            var cctkFolder = Path.Combine(Windows.Storage.ApplicationData.Current.LocalCacheFolder.Path, "Local", "WorkPrep", "CCTK");
            //
            var exePath = Path.Combine(cctkFolder, "cctk.exe");

            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe", // Or "pwsh.exe for modern"
                Arguments = $"-Command & \"{exePath}\" \"{command}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            var process = Process.Start(psi);

            result.Output = await process.StandardOutput.ReadToEndAsync();
            result.Error = await process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync();

            result.ExitCode = process.ExitCode;
        }
        catch (Exception ex)
        {
            result.Error = $"Exception: {ex.Message}";
            result.ExitCode = -1; // Indicate an exception occurred
        }

        return result;
    }


}