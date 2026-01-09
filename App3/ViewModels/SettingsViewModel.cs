using System.Diagnostics;
using System.Reflection;
using System.Windows.Input;
using App3.Contracts.Services;
using App3.Helpers;
using App3.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using Windows.ApplicationModel;


namespace App3.ViewModels;

public partial class SettingsViewModel : ObservableRecipient
{
    //add new
    
    //
    private readonly IThemeSelectorService _themeSelectorService;

    [ObservableProperty]
    private ElementTheme _elementTheme;

    [ObservableProperty]
    private string _versionDescription;

    [ObservableProperty]
    private bool isButtonEnabledReset = true;
    
    

    public ICommand SwitchThemeCommand
    {
        get;
    }
    //for reset


    private readonly WorkPrepViewModel _workPrepViewModel;
   

    //
    public SettingsViewModel(IThemeSelectorService themeSelectorService, WorkPrepViewModel workPrepViewModel)
    {
        //
        _workPrepViewModel = workPrepViewModel;
       
        //
        _themeSelectorService = themeSelectorService;
        _elementTheme = _themeSelectorService.Theme;
        _versionDescription = GetVersionDescription();

        SwitchThemeCommand = new RelayCommand<ElementTheme>(
            async (param) =>
            {
                if (ElementTheme != param)
                {
                    ElementTheme = param;
                    await _themeSelectorService.SetThemeAsync(param);
                }
            });


        
        ResetCommand = new RelayCommand(async () => await ResetAsync(),() => IsButtonEnabledReset);
    }
        public IRelayCommand ResetCommand
    {
        get;
    }
    
    private async Task ResetAsync()
    {
        IsButtonEnabledReset = false;
        try
        {
            await App.GetService<TaskRepository>().ResetAllTasksAsync();

            await _workPrepViewModel.LoadRTasksAsync();
           
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error loading tasks: {ex.Message}");
        }
        IsButtonEnabledReset = true;
    }
    //
    //
    private static string GetVersionDescription()
    {
        Version version;

        if (RuntimeHelper.IsMSIX)
        {
            var packageVersion = Package.Current.Id.Version;

            version = new(packageVersion.Major, packageVersion.Minor, packageVersion.Build, packageVersion.Revision);
        }
        else
        {
            version = Assembly.GetExecutingAssembly().GetName().Version!;
        }

        return $"{"AppDisplayName".GetLocalized()} - {version.Major}.{version.Minor}.{version.Build}.{version.Revision}";
    }
}
