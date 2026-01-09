using App3.ViewModels;

using Microsoft.UI.Xaml.Controls;

namespace App3.Views;

public sealed partial class NotifyEmailPage : Page
{
    public NotifyEmailViewModel ViewModel
    {
        get;
    }

    public NotifyEmailPage()
    {
        ViewModel = App.GetService<NotifyEmailViewModel>();
        InitializeComponent();
    }
}
