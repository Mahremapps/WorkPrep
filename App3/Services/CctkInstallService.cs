using App3.Contracts.Services;
using System;
using System.IO;
using System.Threading.Tasks;

namespace App3.Services;

public class CctkInstallService : ICctkInstallService
{
    public Task InstallIfMissingAsync()
    {
        var localPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var appFolder = Path.Combine(localPath, "AppData", "Local", "WorkPrep", "CCTK");

        if (!Directory.Exists(appFolder))
        {
            Directory.CreateDirectory(appFolder);
        }

        var sourceFolder = Path.Combine(AppContext.BaseDirectory, "icci");

        foreach (var file in Directory.GetFiles(sourceFolder))
        {
            var fileName = Path.GetFileName(file);
            var destFile = Path.Combine(appFolder, fileName);

            if (!File.Exists(destFile))
            {
                File.Copy(file, destFile, overwrite: false);
            }
        }

        return Task.CompletedTask;
    }
}
