using App3.Contracts.Services;
using System;
using System.Diagnostics;
using System.Security.Principal;
using System.Threading;

namespace App3.Services;

public class ElevationService : IElevationService
{
    private Mutex? _mutex;

    public void EnsureSingleInstance()
    {
        bool isNewInstance;
#if DEBUG
        const string mutexName = "Global\\WorkPrep_Debug";
#else
        const string mutexName = "Global\\WorkPrep";
#endif
        try
        {
            _mutex = new Mutex(true, mutexName, out isNewInstance);

            if (!isNewInstance)
            {
                Environment.Exit(-2);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"tytyty{ex.Message}");
            Environment.Exit(-3);
        }
    }

    public bool EnsureRunningAsAdministrator()
    {
        if (IsRunningAsAdministrator())
        {
            return true;
        }

        RestartAsAdministrator();
        return false;
    }

    private static bool IsRunningAsAdministrator()
    {
        var principal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    private static void RestartAsAdministrator()
    {
        var exePath = Process.GetCurrentProcess().MainModule?.FileName;
        if (string.IsNullOrWhiteSpace(exePath))
        {
            return;
        }

        var startInfo = new ProcessStartInfo(exePath)
        {
            UseShellExecute = true,
            Verb = "runas"
        };

        try
        {
            Process.Start(startInfo);
            Environment.Exit(0);
        }
        catch
        {
        }
    }
}
