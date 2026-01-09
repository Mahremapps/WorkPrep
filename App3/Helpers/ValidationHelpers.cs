using System.Text.RegularExpressions;

namespace App3.Helpers;

public static class ValidationHelpers
{
    public static string? ValidateAssetTag(string? assetTag)
    {
        if (string.IsNullOrWhiteSpace(assetTag))
        {
            return "Asset Tag cannot be empty.";
        }

        var trimmedAssetTag = assetTag.Trim();

        if (trimmedAssetTag.Length > 15)
        {
            return "Total length exceeded";
        }

        if (trimmedAssetTag.Length < 7)
        {
            return "Asset Tag must be at least 7 characters.";
        }

        if (!Regex.IsMatch(trimmedAssetTag, "^[a-zA-Z0-9\\-]+$"))
        {
            return "Asset Tag contains invalid characters.";
        }

        return null;
    }

    public static string? ValidateUsernames(string? usernames)
    {
        if (string.IsNullOrWhiteSpace(usernames))
        {
            return "Usernames cannot be empty.";
        }

        if (usernames.Length > 50)
        {
            return "Total length exceeded";
        }

        var trimmedUsernames = usernames.Trim();
        var usernamesV = trimmedUsernames.Split(',');

        foreach (var username in usernamesV)
        {
            var trimmedUsername = username.Trim();

            if (trimmedUsername.Length < 3)
            {
                return $"Username '{trimmedUsername}' must be at least 3 characters.";
            }

            if (!Regex.IsMatch(trimmedUsername, "^[a-zA-Z\\\\]+$"))
            {
                return $"Username '{trimmedUsername}' contains invalid characters.";
            }
        }

        return null;
    }
}
