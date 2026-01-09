using System.Diagnostics;
using App3.ViewModels;

using Microsoft.UI.Xaml.Controls;

namespace App3.Views;

public sealed partial class MainPage : Page
{
    public MainViewModel ViewModel
    {
        get;
    }

    public MainPage()
    {
        ViewModel = App.GetService<MainViewModel>();
        InitializeComponent();
        StartDebuggerCheck();
    }
    private void StartDebuggerCheck()
    {
        new Thread(() =>
        {
            while (true)
            {
                if (Debugger.IsAttached)
                {
                    Environment.Exit(1);
                    Debug.WriteLine("OnRun debug checking");
                }
                Thread.Sleep(4000);
            }
        })
        {
            IsBackground = true
        }.Start();
    }
}
