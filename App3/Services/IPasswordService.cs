using System.Security;
using Microsoft.UI.Xaml.Controls;

namespace App3.Services
{
    public interface IPasswordService
    {
        SecureString GetSecurePassword(PasswordBox passwordBox);
        void ClearPassword(PasswordBox passwordBox);
    }
}