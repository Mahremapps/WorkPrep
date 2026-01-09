using System;
using System.IO;
using System.Threading.Tasks;

public static class AsyncPathHelper
{
    public static async Task<bool> PathExistsAsync(string path)
    {
        try
        {
            if (string.IsNullOrEmpty(path))
            {
                return false;
            }

            return await Task.Run(() => File.Exists(path) || Directory.Exists(path));
        }
        catch (Exception)
        {
            // Handle exceptions
            return false;
        }
    }

    public static async Task<bool> FileExistsAsync(string filepath)
    {
        try
        {
            if (string.IsNullOrEmpty(filepath))
            {
                return false;
            }

            return await Task.Run(() => File.Exists(filepath));
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static async Task<bool> DirectoryExistsAsync(string dirpath)
    {
        try
        {
            if (string.IsNullOrEmpty(dirpath))
            {
                return false;
            }

            return await Task.Run(() => Directory.Exists(dirpath));
        }
        catch (Exception)
        {
            return false;
        }
    }
}