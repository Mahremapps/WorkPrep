using System.Collections.ObjectModel;
using App3.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Windows.Input; // For ICommand
using System;
using CommunityToolkit.Mvvm.Input;

namespace App3.Views;

public sealed partial class ItemTrPrepPage : Page
{
    public ItemTrPrepViewModel ViewModel
    {
        get;
    }

    public ItemTrPrepPage()
    {
        ViewModel = App.GetService<ItemTrPrepViewModel>();
        InitializeComponent();
        DataContext = ViewModel;
       
    }


    private void TwoState_Checked(object sender, RoutedEventArgs e)
    {
        if (sender is CheckBox checkBox)
        {
            // This code will execute when the CheckBox transitions to the Checked state.
            System.Diagnostics.Debug.WriteLine($"CheckBox '{checkBox.Content}' is Checked.");
            // You can perform actions based on the Checked state here.
            // For example, enable or disable other UI elements, update data, etc.
        }
    }

    private void TwoState_Unchecked(object sender, RoutedEventArgs e)
    {
        if (sender is CheckBox checkBox)
        {
            // This code will execute when the CheckBox transitions to the Unchecked state.
            System.Diagnostics.Debug.WriteLine($"CheckBox '{checkBox.Content}' is Unchecked.");
            // You can perform actions based on the Unchecked state here.
            // For example, disable previously enabled UI elements, revert data changes, etc.
        }
    }
}


