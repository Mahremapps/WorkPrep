using CommunityToolkit.Mvvm.ComponentModel;

namespace App3.Models;

public partial class DynamicItem: ObservableObject
{
    [ObservableProperty]
    public string? dynamicAsset;

}
