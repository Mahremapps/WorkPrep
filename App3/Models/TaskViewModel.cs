using CommunityToolkit.Mvvm.ComponentModel;

namespace App3.Models;

public partial class TaskViewModel : ObservableObject
{
    public TaskViewModel(string taskName)
    {
        TaskName = taskName;
    }

    public string TaskName
    {
        get;
    }

    [ObservableProperty]
    private bool isEnabled = true;

    [ObservableProperty]
    private bool isResetEnabled;

    [ObservableProperty]
    private bool isInProgress;

    [ObservableProperty]
    private string status = "Pending";

    [ObservableProperty]
    private string output = string.Empty;

    [ObservableProperty]
    private string icon = string.Empty;

    [ObservableProperty]
    private string iconColor = "Gray";
}
