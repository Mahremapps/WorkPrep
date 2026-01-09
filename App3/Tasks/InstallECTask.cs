using System.Diagnostics;
using System.Security;
using System.Runtime.InteropServices;
using App3.Helpers; // Assuming PowerShellResult is in Helpers

namespace App3.Tasks;

public class InstallECTask
{
    public async Task<PowerShellResult> RunAsync(string networkFilePath, string domain, string username, SecureString password, string arguments = "/silent")
    {
        PowerShellResult result = new PowerShellResult();

        string tempFilePath = Path.Combine(Path.GetTempPath(), Path.GetFileName(networkFilePath));

        string driveLetter = FindAvailableDriveLetter();

        if (string.IsNullOrEmpty(driveLetter))
        {
            result.Error = "No available drive letters.";
            result.ExitCode = -3;
            return result;
        }

        try
        {
            // Map network drive
            bool mapSuccess = await MapNetworkDrive(driveLetter, Path.GetDirectoryName(networkFilePath), domain, username, password);
            if (!mapSuccess)
            {
                result.Error = "Failed to map network drive.";
                result.ExitCode = -4;
                return result;
            }

            // Copy file from mapped drive asynchronously
            string localNetworkFilePath = networkFilePath.Replace(Path.GetDirectoryName(networkFilePath), $"{driveLetter}:");

            await CopyFileAsync(localNetworkFilePath, tempFilePath, true);

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = tempFilePath,
                Arguments = arguments,
                UseShellExecute = false,
                Verb = "runas",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using (Process process = new Process { StartInfo = psi })
            {
                process.Start();

                result.Output = await process.StandardOutput.ReadToEndAsync();
                result.Error = await process.StandardError.ReadToEndAsync();

                await process.WaitForExitAsync(); // Use the async version

                result.ExitCode = process.ExitCode;
            }
        }
        catch (Exception ex)
        {
            result.Error = $"Exception: {ex.Message}";
            result.ExitCode = -1;
        }
        finally
        {
            try
            {
                File.Delete(tempFilePath);
            }
            catch (Exception cleanupEx)
            {
                result.Error += $"\nCleanup Exception: {cleanupEx.Message}";
            }

            // Unmap network drive
            await UnmapNetworkDrive(driveLetter);
        }

        return result;
    }

    private async Task CopyFileAsync(string sourcePath, string destinationPath, bool overwrite)
    {
        using (var sourceStream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, true)) // Use asynchronous I/O
        using (var destinationStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, true)) // Use asynchronous I/O
        {
            await sourceStream.CopyToAsync(destinationStream);
        }
    }

    private string FindAvailableDriveLetter()
    {
        for (var c = 'Z'; c >= 'Q'; c--)
        {
            var drive = $"{c}:\\";
            if (!Directory.Exists(drive))
            {
                return c.ToString();
            }
        }
        return null; // No available drive letters
    }

    private async Task<bool> MapNetworkDrive(string driveLetter, string networkPath, string domain, string username, SecureString password)
    {
        try
        {
            IntPtr unmanagedString = Marshal.SecureStringToGlobalAllocUnicode(password);
            string managedPassword = Marshal.PtrToStringUni(unmanagedString);

            // Run the process asynchronously
            await RunProcessAsync("net", $"use {driveLetter}: \"{networkPath}\" /user:\"{domain}\\{username}\" \"{managedPassword}\" /persistent:no");

            Marshal.ZeroFreeGlobalAllocUnicode(unmanagedString);

            return Directory.Exists($"{driveLetter}:\\");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error mapping drive: {ex.Message}");
            return false;
        }
    }

    private async Task UnmapNetworkDrive(string driveLetter)
    {
        try
        {
            // Run the process asynchronously
            await RunProcessAsync("net", $"use {driveLetter}: /delete /y");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error unmapping drive: {ex.Message}");
        }
    }

    private async Task RunProcessAsync(string fileName, string arguments)
    {
        ProcessStartInfo psi = new ProcessStartInfo(fileName, arguments);
        psi.UseShellExecute = false;
        psi.RedirectStandardOutput = true;
        psi.RedirectStandardError = true;
        psi.CreateNoWindow = true;

        using (Process process = new Process { StartInfo = psi })
        {
            process.Start();
            await process.WaitForExitAsync(); // Use the async version
        }
    }
}