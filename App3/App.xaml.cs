using App3.Activation;
using App3.Contracts.Services;
using App3.Core.Contracts.Services;
using App3.Core.Services;
using App3.Models;
//using App3.Notifications;
using App3.Helpers;
using App3.Services;
using App3.ViewModels;
using App3.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Xaml;
using System;
using System.Diagnostics;

namespace App3;

public partial class App : Application
{
    public IHost Host
    {
        get;
    }

    public static T? GetService<T>()
        where T : class
    {
        if ((App.Current as App)!.Host.Services.GetService(typeof(T)) is not T service)
        {
            throw new ArgumentException($"{typeof(T)} needs to be registered in ConfigureServices within App.xaml.cs.");
        }

        return service;
    }

    public static WindowEx MainWindow { get; } = new MainWindow();

    public static UIElement? AppTitlebar
    {
        get; set;
    }
    
    public App()
    {
        InitializeComponent();

        Host = Microsoft.Extensions.Hosting.Host.
            CreateDefaultBuilder().
            UseContentRoot(AppContext.BaseDirectory).
            ConfigureServices((context, services) =>
            {
                // Default Activation Handler
                services.AddTransient<ActivationHandler<LaunchActivatedEventArgs>, DefaultActivationHandler>();

                // Other Activation Handlers
                //services.AddTransient<IActivationHandler, AppNotificationActivationHandler>();

                // Services
                //services.AddSingleton<IAppNotificationService, AppNotificationService>();
                services.AddSingleton<ICctkInstallService, CctkInstallService>();
                services.AddSingleton<IElevationService, ElevationService>();
                services.AddSingleton<ILocalSettingsService, LocalSettingsService>();
                services.AddSingleton<IStartupInitializationService, StartupInitializationService>();
                services.AddSingleton<IThemeSelectorService, ThemeSelectorService>();
                services.AddTransient<INavigationViewService, NavigationViewService>();

                services.AddSingleton<IActivationService, ActivationService>();
                services.AddSingleton<IPageService, PageService>();
                services.AddSingleton<INavigationService, NavigationService>();

                //Password Services
                services.AddSingleton<IPasswordService, PasswordService>();
                services.AddSingleton<ServiceDeskClient>();
                services.AddSingleton<IWorkPrepApiService, WorkPrepApiService>();
                services.AddSingleton<IWorkPrepTaskService, WorkPrepTaskService>();
                services.AddSingleton<IWorkPrepValidationService, WorkPrepValidationService>();
                services.AddSingleton<IDatabaseService, DatabaseService>();
                services.AddSingleton<ISystemInfoCollector, SystemInfoCollector>();
                services.AddSingleton<TaskRepository>();
                // Core Services
                services.AddSingleton<IFileService, FileService>();

                // Views and ViewModels
                services.AddTransient<SettingsViewModel>();
                services.AddTransient<SettingsPage>();
                services.AddTransient<NotifyEmailViewModel>();
                services.AddTransient<NotifyEmailPage>();
                services.AddSingleton<ItemTrPrepViewModel>();
                services.AddTransient<ItemTrPrepPage>();
                services.AddSingleton<WorkPrepViewModel>();
                services.AddSingleton<DynamicItem>();
                services.AddTransient<WorkPrepPage>();
                services.AddTransient<MainViewModel>();
                services.AddTransient<MainPage>();
                services.AddTransient<ShellPage>();
                services.AddTransient<ShellViewModel>();

                // Configuration
                services.Configure<LocalSettingsOptions>(context.Configuration.GetSection(nameof(LocalSettingsOptions)));
                services.Configure<ServiceDeskOptions>(context.Configuration.GetSection(nameof(ServiceDeskOptions)));
            }).
            Build();

        //GetService<IAppNotificationService>().Initialize();
        PreventDebugging();
        PreventMemoryInjection();
        UnhandledException += App_UnhandledException;

    }

    private static void PreventDebugging()
    {
        if (Debugger.IsAttached || Debugger.IsLogging())
        {
            Environment.Exit(1);
            Debug.WriteLine("Debugger detected by antidebugger");
        }
    }
    private static void PreventMemoryInjection()
    {
        try
        {
            var process = Process.GetCurrentProcess();
            foreach (ProcessModule module in process.Modules)
            {
                var moduleName = module.ModuleName.ToLower();
                if (moduleName.Contains("cheatengine") || moduleName.Contains("dnspy") || moduleName.Contains("ollydbg"))
                {
                    Environment.Exit(1);
                }
            }
            Debug.WriteLine("Memprotpassed");

        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Memory proctection check failed:{ex.Message}");
        }
    }
    private void App_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        // TODO: Log and handle exceptions as appropriate.
    }

    protected async override void OnLaunched(LaunchActivatedEventArgs args)
    {
        base.OnLaunched(args);

        //GetService<IAppNotificationService>().Show(string.Format("AppNotificationSamplePayload".GetLocalized(), AppContext.BaseDirectory));
        await GetService<IActivationService>().ActivateAsync(args);
    }
}
