using Microsoft.UI.Xaml.Controls;
using App3.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Navigation;

namespace App3.Views;

public sealed partial class WorkPrepPage : Page
{
    public WorkPrepViewModel ViewModel
    {
        get;
    }

    public WorkPrepPage()
    {
        this.InitializeComponent();
        ViewModel = App.GetService<WorkPrepViewModel>();
        this.DataContext = ViewModel;
    }

    protected override async void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        await ViewModel.InitializeAsync();
    }

    
}
