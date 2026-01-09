using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App3.Helpers;

namespace App3.Tasks
{
    public class DeleteAdminTask
    {
        public async Task<PowerShellResult> RunAsync()
        {
            string combinedCommands = "net user 00000010 /delete && rmdir /s /q c:\\Users\\00000010";

            // Check if the local 00000010 user exists
            string checkUser = "Get-LocalUser 00000010 -ErrorAction SilentlyContinue";
            PowerShellResult checkUserResult = await PowerShellHelper.RunPowerShellCommandAsync(checkUser);
            
            if (checkUserResult.Output.Trim()=="" || string.IsNullOrEmpty(checkUserResult.Output))
            {
                Debug.WriteLine("User 00000010 does not exist or error checking user.");
                // Return a PowerShellResult with an error indication
                PowerShellResult notExist = new PowerShellResult();
                notExist.ExitCode = 2;
                notExist.Error = "The user name could not be found.";
                combinedCommands = "rmdir /s /q c:\\Users\\00000010";

            }

            // Check if the local 00000010 user profile exists
            string checkUserPath = "c:\\Users\\00000010";
            bool checkUserPathResult = await AsyncPathHelper.PathExistsAsync(checkUserPath);

            if (!checkUserPathResult)
            {
                // Return a PowerShellResult with an error indication
                PowerShellResult notExist = new PowerShellResult();
                notExist.ExitCode = 2;
                notExist.Error = "The user and user profile not exists.";
                if (combinedCommands == "rmdir /s /q c:\\Users\\00000010")
                {
                    return notExist;
                }
                else
                {
                    combinedCommands = "net user 00000010 /delete";

                }

            }
                   
            return await PowerShellHelper.RunPowerShellCommandAsync(combinedCommands,"DelAdmin",1);
        }

    }
}
