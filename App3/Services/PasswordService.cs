using System.Security;
using Microsoft.UI.Xaml.Controls;

namespace App3.Services;

public class PasswordService : IPasswordService
{
    public SecureString GetSecurePassword(PasswordBox passwordBox)
    {
        if (passwordBox == null)
        {
            return null; // Return null if passwordBox is null
        }

        if (string.IsNullOrEmpty(passwordBox.Password))
        {
            return null; // Return null if PasswordBox.Password is empty
        }

        return ConvertToSecureString(passwordBox.Password);
    }

    public void ClearPassword(PasswordBox passwordBox)
    {
        if (passwordBox != null)
        {
            passwordBox.Password = "";
        }
    }

    private SecureString ConvertToSecureString(string password)
    {
        if (password == null)
        {
            throw new ArgumentNullException("password");
        }

        SecureString securePassword = new SecureString();
        foreach (var c in password)
        {
            securePassword.AppendChar(c);
        }
        securePassword.MakeReadOnly();
        return securePassword;
    }
}