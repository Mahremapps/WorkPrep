using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Security;
using App3.Helpers;
using App3.Models;
using App3.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Controls;


namespace App3.ViewModels;

public partial class WorkPrepViewModel : ObservableRecipient
{
    private bool _isInitialized;
    //add new
    private readonly TaskRepository _taskRepository;
    private readonly Dictionary<string, Action> _taskCommandNotifiers = [];

    [ObservableProperty]
    private SystemInfoItem _systemInfo;

    [ObservableProperty]
    private DynamicItem _dynamicItem;
    //end add new
    private readonly IPasswordService _passwordService;

    [ObservableProperty]
    private double taskProgress;

    [ObservableProperty]
    private string? currentDateTime;

    [ObservableProperty]
    private bool isButtonEnabledR = true; // for report

    [ObservableProperty]
    private bool expander5 = true;

    [ObservableProperty]
    private bool expander00 = true;

    [ObservableProperty]
    private bool expander8 = true;

    [ObservableProperty]
    private bool expander9 = true;

    [ObservableProperty]
    private bool expander10 = true;

    [ObservableProperty]
    private string? usernames;

    [ObservableProperty]
    private string? assettag;

    [ObservableProperty]
    private string? selectedAppName;

    [ObservableProperty]
    private string? selectedTechName;

    [ObservableProperty]
    private string? selectedEngName;

    [ObservableProperty]
    private string? selectedECLocName;

    // Add Properties for Network Credentials
    [ObservableProperty]
    private string? networkFilePath;

    [ObservableProperty]
    private string? requestNumber;

    [ObservableProperty]
    private string? requestNumber1;

    [ObservableProperty]
    private string? username;

    public ObservableCollection<string> MsiAppNames
    {
        get;
    } =
    [
        "Local Office EC Agent Installer",
        "Harbor EC Agent Installer",
        "LAM 13 EC Agent Installer",
        "LAM 75 EC Agent Installer",
        "ZHD 21 EC Agent Installer",
        "LAM 22 EC Agent Installer"
    ];
    public ObservableCollection<string> OUTechNames
    {
        get;
    } =
    [
        "Yunus Taganov (HAZ)",
        "Maksat Atayev (HAZ)"
    ];

    public ObservableCollection<string> ECEngNames
    {
        get;
    } =
    [
        "Alex Chervyakov (HAZ)",
        "Mohammad AlNahhas (DXB)",
        "Ahmed Quddoos (DXB)"
    ];

    public ObservableCollection<string> ECLocNames
    {
        get;
    } =
    [
        "Local Office",
        "Harbor",
        "LAM 13",
        "LAM 22",
        "LAM 75",
        "ZHD 21"
    ];

    private readonly DispatcherQueue _dispatcherQueue;
    private readonly IWorkPrepApiService _workPrepApiService;
    private readonly IWorkPrepTaskService _workPrepTaskService;
    private readonly IWorkPrepValidationService _validationService;

    private readonly Dictionary<string, TaskViewModel> _taskLookup = [];

    public ObservableCollection<TaskViewModel> TaskItems
    {
        get;
    } = [];

    public WorkPrepViewModel(
        IPasswordService passwordService,
        TaskRepository taskRepository,
        DynamicItem dynamicItem,
        IWorkPrepApiService workPrepApiService,
        IWorkPrepTaskService workPrepTaskService,
        IWorkPrepValidationService validationService) //new ipassword service //end new
    {

        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();

        _taskRepository = taskRepository;
        _dynamicItem = dynamicItem;
        //new
        _passwordService = passwordService;
        _workPrepApiService = workPrepApiService;
        _workPrepTaskService = workPrepTaskService;
        _validationService = validationService;
        //end new

        InitializeTaskItems();

        //for report
        ReportCommand = new RelayCommand(async () => await ReportAsync(), () => IsButtonEnabledR);
        //end for report

        AddAssetCommand = new RelayCommand(async () => await AddAssetAsync(), () => GetTaskViewModel("AddAsset").IsEnabled);

        ResetAssetCommand = new RelayCommand(async () => await ResetAssetAsync(), () => GetTaskViewModel("AddAsset").IsResetEnabled);

        EnableWolCommand = new RelayCommand(async () => await EnableWolAsync(), () => GetTaskViewModel("EnableWOL").IsEnabled);

        CheckTpmCommand = new RelayCommand(async () => await CheckTpmAsync(), () => GetTaskViewModel("CheckTpmStatus").IsEnabled);

        CheckBIOSCommand = new RelayCommand(async () => await CheckBIOSAsync(), () => GetTaskViewModel("CheckBIOSMode").IsEnabled);

        CheckSleepCommand = new RelayCommand(async () => await CheckSleepAsync(), () => GetTaskViewModel("CheckSleepSetting").IsEnabled);

        DeleteAdminCommand = new RelayCommand(async () => await DeleteAdminAsync(), () => GetTaskViewModel("DeleteLocalAdmin").IsEnabled);

        AddTechCommand = new RelayCommand(async () => await AddTechAsync(), () => GetTaskViewModel("AddTech").IsEnabled);

        AddUserCommand = new RelayCommand(async () => await AddUserAsync(), () => GetTaskViewModel("AddUser").IsEnabled);

        UntickIPv6Command = new RelayCommand(async () => await UntickIPv6Async(), () => GetTaskViewModel("UntickIPv6").IsEnabled);

        SetTRLCommand = new RelayCommand(async () => await SetTRLAsync(), () => GetTaskViewModel("SetTRL").IsEnabled);

        InstallECCommand = new RelayCommand<PasswordBox>(async (passwordBox) => await InstallECAsync(passwordBox), (passwordBox) => GetTaskViewModel("InstallEC").IsEnabled);

        CorrectOUCommand = new RelayCommand(async () => await CorrectOUAsync(), () => GetTaskViewModel("CorrectOU").IsEnabled);

        CorrectECCommand = new RelayCommand(async () => await CorrectECAsync(), () => GetTaskViewModel("CorrectEC").IsEnabled);

        CheckAppsCommand = new RelayCommand(async () => await CheckAppsAsync(), () => GetTaskViewModel("CheckApps").IsEnabled);

        InitializeTaskCommandNotifiers();

        TaskProgress = 0;
        CurrentDateTime = "Last update: " + DateTime.Now.ToString("G");


    }

    private void InitializeTaskItems()
    {
        AddTaskViewModel("AddAsset");
        AddTaskViewModel("EnableWOL");
        AddTaskViewModel("CheckTpmStatus");
        AddTaskViewModel("CheckBIOSMode");
        AddTaskViewModel("CheckSleepSetting");
        AddTaskViewModel("DeleteLocalAdmin");
        AddTaskViewModel("AddTech");
        AddTaskViewModel("AddUser");
        AddTaskViewModel("UntickIPv6");
        AddTaskViewModel("SetTRL");
        AddTaskViewModel("InstallEC");
        AddTaskViewModel("CorrectOU");
        AddTaskViewModel("CorrectEC");
        AddTaskViewModel("CheckApps");
    }

    private void AddTaskViewModel(string taskName)
    {
        var taskViewModel = new TaskViewModel(taskName);
        TaskItems.Add(taskViewModel);
        _taskLookup[taskName] = taskViewModel;
    }

    private TaskViewModel GetTaskViewModel(string taskName)
    {
        return _taskLookup[taskName];
    }

    private void InitializeTaskCommandNotifiers()
    {
        _taskCommandNotifiers["AddAsset"] = () =>
        {
            AddAssetCommand.NotifyCanExecuteChanged();
            ResetAssetCommand.NotifyCanExecuteChanged();
        };
        _taskCommandNotifiers["EnableWOL"] = () => EnableWolCommand.NotifyCanExecuteChanged();
        _taskCommandNotifiers["CheckTpmStatus"] = () => CheckTpmCommand.NotifyCanExecuteChanged();
        _taskCommandNotifiers["CheckBIOSMode"] = () => CheckBIOSCommand.NotifyCanExecuteChanged();
        _taskCommandNotifiers["CheckSleepSetting"] = () => CheckSleepCommand.NotifyCanExecuteChanged();
        _taskCommandNotifiers["DeleteLocalAdmin"] = () => DeleteAdminCommand.NotifyCanExecuteChanged();
        _taskCommandNotifiers["AddTech"] = () => AddTechCommand.NotifyCanExecuteChanged();
        _taskCommandNotifiers["AddUser"] = () => AddUserCommand.NotifyCanExecuteChanged();
        _taskCommandNotifiers["UntickIPv6"] = () => UntickIPv6Command.NotifyCanExecuteChanged();
        _taskCommandNotifiers["SetTRL"] = () => SetTRLCommand.NotifyCanExecuteChanged();
        _taskCommandNotifiers["InstallEC"] = () => InstallECCommand.NotifyCanExecuteChanged();
        _taskCommandNotifiers["CorrectOU"] = () => CorrectOUCommand.NotifyCanExecuteChanged();
        _taskCommandNotifiers["CorrectEC"] = () => CorrectECCommand.NotifyCanExecuteChanged();
        _taskCommandNotifiers["CheckApps"] = () => CheckAppsCommand.NotifyCanExecuteChanged();
    }

    private void NotifyTaskCommand(string taskName)
    {
        if (_taskCommandNotifiers.TryGetValue(taskName, out var notifier))
        {
            notifier();
        }
    }

    private void UpdateUi(Action update)
    {
        _dispatcherQueue.TryEnqueue(() => update());
    }

    private async Task RefreshTaskAsync(string taskName)
    {
        await LoadTasksAsync();
        NotifyTaskCommand(taskName);
    }

    public async Task InitializeAsync()
    {
        if (_isInitialized)
        {
            return;
        }

        _isInitialized = true;

        if (_taskRepository == null)
        {
            Debug.WriteLine("TaskRepository service not found.");
            return;
        }

        var systemInfo = await LoadSystemInfoAsync();

        var assetTagInDb = systemInfo?.Asset;
        if (!string.IsNullOrEmpty(assetTagInDb) && assetTagInDb != "Asset Tag: ")
        {
            await SaveTaskItem("AddAsset", "Done", $"{assetTagInDb}");
            var addAssetTask = GetTaskViewModel("AddAsset");
            addAssetTask.IsEnabled = false; // Disable because asset is set
            addAssetTask.IsResetEnabled = true; // Enable because asset can reset
            AddAssetCommand.NotifyCanExecuteChanged();
            ResetAssetCommand.NotifyCanExecuteChanged();
        }

        await LoadTasksAsync();
    }
    private async Task<SystemInfoItem?> LoadSystemInfoAsync()
    {
        var systemInfo = await _taskRepository.GetSystemInfoAsync();
        UpdateUi(() =>
        {
            SystemInfo = systemInfo;
            if (systemInfo != null)
            {
                DynamicItem.DynamicAsset = systemInfo.Asset;
            }
        });
        return systemInfo;
    }

    public IRelayCommand ReportCommand
    {
        get;
    }
    public IRelayCommand AddAssetCommand
    {
        get;
    }
    public IRelayCommand ResetAssetCommand
    {
        get;
    }
    public IRelayCommand EnableWolCommand
    {
        get;
    }
    public IRelayCommand CheckTpmCommand
    {
        get;
    }
    public IRelayCommand CheckBIOSCommand
    {
        get;
    }
    public IRelayCommand CheckSleepCommand
    {
        get;
    }
    public IRelayCommand DeleteAdminCommand
    {
        get;
    }
    public IRelayCommand AddTechCommand
    {
        get;
    }
    public IRelayCommand AddUserCommand
    {
        get;
    }
    public IRelayCommand UntickIPv6Command
    {
        get;
    }
    public IRelayCommand SetTRLCommand
    {
        get;
    }
    public IRelayCommand InstallECCommand
    {
        get;
    }
    public IRelayCommand CorrectOUCommand
    {
        get;
    }
    public IRelayCommand CorrectECCommand
    {
        get;
    }
    public IRelayCommand CheckAppsCommand
    {
        get;
    }
    public async Task LoadTasksAsync()
    {
        try
        {
            var tasks = await _taskRepository.GetAllTasksAsync();
            _dispatcherQueue.TryEnqueue(() =>
            {
                var tempProgress = 0;
                foreach (var task in tasks)
                {
                    //update progress bar
                    if (task.TaskStatus == "Done")
                    {
                        tempProgress += 1;
                    }
                    UpdateTaskViewModel(task);
                }
                //update progress function
                TaskProgress = tempProgress * 10;
            });
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error loading tasks: {ex.Message}");
        }
    }

    private void UpdateTaskViewModel(TaskItem task)
    {
        var taskViewModel = GetTaskViewModel(task.TaskName);
        taskViewModel.Status = task.TaskStatus;
        taskViewModel.Output = task.TaskOutput;
        taskViewModel.IsEnabled = task.TaskStatus != "Done";
        taskViewModel.Icon = task.TaskStatus == "Done" ? "\uEC61" : "\uE814";
        taskViewModel.IconColor = task.TaskStatus == "Done" ? "#2E8B57" : "#FFBF00";

        if (task.TaskName == "AddAsset")
        {
            taskViewModel.IsResetEnabled = task.TaskStatus == "Done";
        }

        UpdateExpanders(task);
        NotifyTaskCommand(task.TaskName);
    }

    private void UpdateExpanders(TaskItem task)
    {
        var isPending = task.TaskStatus != "Done";
        if (task.TaskName == "AddAsset")
        {
            Expander00 = isPending;
        }

        if (task.TaskName is "AddTech" or "AddUser")
        {
            Expander5 = isPending;
        }

        if (task.TaskName == "InstallEC")
        {
            Expander8 = isPending;
        }

        if (task.TaskName == "CorrectOU")
        {
            Expander9 = isPending;
        }

        if (task.TaskName == "CorrectEC")
        {
            Expander10 = isPending;
        }
    }
    //
    public Task LoadRTasksAsync()
    {
        try
        {
            _dispatcherQueue.TryEnqueue(() =>
            {
                foreach (var taskViewModel in TaskItems)
                {
                    if (taskViewModel.TaskName == "AddAsset")
                    {
                        continue;
                    }
                    taskViewModel.IsEnabled = true;
                    taskViewModel.IsResetEnabled = false;
                    taskViewModel.IsInProgress = false;
                    taskViewModel.Status = "Pending";
                    taskViewModel.Output = string.Empty;
                    taskViewModel.Icon = string.Empty;
                    taskViewModel.IconColor = "Gray";
                    NotifyTaskCommand(taskViewModel.TaskName);
                }

                Expander00 = true;
                if (SystemInfo?.Asset is null || SystemInfo.Asset == "Asset Tag: ")
                {
                    Expander00 = true;
                }
                Expander5 = true;
                Expander8 = true;
                Expander9 = true;
                Expander10 = true;

                //update progress function
                TaskProgress = 0;

            });
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error reseting tasks: {ex.Message}");
        }

        return Task.CompletedTask;
    }
    //for report
    private async Task ReportAsync()
    {
        IsButtonEnabledR = false;
        ReportCommand.NotifyCanExecuteChanged();

        try
        {
            var tasks = await _taskRepository.GetAllTasksAsync();
            ReportResult psResult = await _workPrepTaskService.RunReportAsync(tasks, SystemInfo);

            _dispatcherQueue.TryEnqueue(() =>
            {
                if (psResult.ExitCode != 0)
                {
                    // Place for result evaluation

                }
                else
                {
                    // Place for result evaluation

                }
                IsButtonEnabledR = true;
                ReportCommand.NotifyCanExecuteChanged();
            });
        }
        catch (Exception)
        {
            _ = _dispatcherQueue.TryEnqueue(() =>
            {
                // Place for exception error evaluation
                IsButtonEnabledR = true;
                ReportCommand.NotifyCanExecuteChanged();
            });
        }
        //UpdateDateTime();
    }
    //end for report
    //Asset
    private async Task AddAssetAsync()//
    {
        var addAssetTask = GetTaskViewModel("AddAsset");
        addAssetTask.IsEnabled = false;
        addAssetTask.IsResetEnabled = false;
        addAssetTask.IsInProgress = true;
        NotifyTaskCommand("AddAsset");
                    
        var validationError = _validationService.ValidateAssetTag(Assettag);

        if (validationError != null)
        {
            addAssetTask.Output = validationError;
            await SaveTaskItem("AddAsset", "Failed", addAssetTask.Output);
            addAssetTask.IsEnabled = true; // Re-enable button on error
            await RefreshTaskAsync("AddAsset"); // Update CanExecute after UI changes
        }
        else
        {
            try
            {
                var trimmedAssettag = Assettag!.Trim();
                PowerShellResult psResult = await _workPrepTaskService.AddAssetAsync(trimmedAssettag.ToUpper()); // Use properties                       
                if (psResult.ExitCode != 0)
                {
                    addAssetTask.Output = psResult.ExitCode + " " + psResult.Output;
                    await SaveTaskItem("AddAsset", "Failed", addAssetTask.Output);
                }
                else
                {
                    addAssetTask.Output = psResult.Output;
                    await SaveTaskItem("AddAsset", "Done", addAssetTask.Output);
                    await UpdateAssetItem($"Asset Tag: {trimmedAssettag.ToUpper()}");
                    await LoadSystemInfoAsync();
                }

                await RefreshTaskAsync("AddAsset"); // Update CanExecute after UI changes
            }
            catch (Exception ex)
            {
                addAssetTask.Output = $"Error adding Asset Tag catch: {ex.Message}";
                await SaveTaskItem("AddAsset", "Error", addAssetTask.Output);
                await RefreshTaskAsync("AddAsset");
            }
            //
        }

        addAssetTask.IsInProgress = false;
    }
    //Reset Asset
    private async Task ResetAssetAsync()
    {
        var addAssetTask = GetTaskViewModel("AddAsset");
        addAssetTask.IsResetEnabled = false; // Disable button immediately
        addAssetTask.IsInProgress = true;
        NotifyTaskCommand("AddAsset"); // Notify CanExecute

        try
        {
            PowerShellResult psResult = await _workPrepTaskService.ResetAssetAsync();

            if (psResult.ExitCode != 0)
            {
                addAssetTask.Output = $"Error. Asset Tag not reset  {psResult.ExitCode}";
                await SaveTaskItem("AddAsset", "Failed", addAssetTask.Output);
            }
            else
            {
                var resetOutput = psResult.Output?.Trim().Replace("\r\n", "\n").Replace("\r", "\n");

                if (resetOutput != null)
                {
                    if (resetOutput.Contains("cleared", StringComparison.OrdinalIgnoreCase))
                    {
                        addAssetTask.Output = "Asset Tag cleared";
                        await DeleteTaskItem("AddAsset");
                        await UpdateAssetItem("Asset Tag:");
                        await LoadSystemInfoAsync();
                    }
                    else
                    {
                        addAssetTask.Output = "Asset Tag not reset";
                        await SaveTaskItem("AddAsset", "Failed", addAssetTask.Output);
                    }
                }
                else
                {
                    addAssetTask.Output = "Error reseting Asset Tag.";
                    await SaveTaskItem("AddAsset", "Failed", addAssetTask.Output);
                }
            }

            await RefreshTaskAsync("AddAsset"); // Update CanExecute after UI changes
        }
        catch (Exception ex)
        {
            addAssetTask.Output = $"Error checking Asset Tag: {ex.Message}";
            await SaveTaskItem("AddAsset", "Error", addAssetTask.Output);
            await RefreshTaskAsync("AddAsset");
            Debug.WriteLine($"Error checking Asset Tag: {ex.Message}");
        }
        addAssetTask.IsInProgress = false;
    }
    //WOL
    private async Task EnableWolAsync()
    {
        var wolTask = GetTaskViewModel("EnableWOL");
        wolTask.IsEnabled = false; // Disable button immediately
        wolTask.IsInProgress = true;
        NotifyTaskCommand("EnableWOL"); // Notify CanExecute

        try
        {
            PowerShellResult psResult = await _workPrepTaskService.EnableWolAsync();

            if (psResult.ExitCode != 0)
            {
                wolTask.Output = $"Error. WOL not supported {psResult.ExitCode}";
                await SaveTaskItem("EnableWOL", "Failed", wolTask.Output);
            }
            else
            {
                var wolOutput = psResult.Output?.Trim().Replace("\r\n", "\n").Replace("\r", "\n");

                if (wolOutput != null)
                {
                    if (wolOutput.Contains("enabled", StringComparison.OrdinalIgnoreCase))
                    {
                        wolTask.Output = "Wake On LAN enabled";
                        await SaveTaskItem("EnableWOL", "Done", wolTask.Output);
                    }
                    else
                    {
                        wolTask.Output = "WOL not enabled";
                        await SaveTaskItem("EnableWOL", "Failed", wolTask.Output);
                    }
                }
                else
                {
                    wolTask.Output = "Error checking WOL.";
                    await SaveTaskItem("EnableWOL", "Failed", wolTask.Output);
                }
            }

            await RefreshTaskAsync("EnableWOL"); // Update CanExecute after UI changes
        }
        catch (Exception ex)
        {
            wolTask.Output = $"Error checking WOL: {ex.Message}";
            await SaveTaskItem("EnableWOL", "Error", wolTask.Output);
            await RefreshTaskAsync("EnableWOL");
            Debug.WriteLine($"Error checking WOL: {ex.Message}");
        }
        wolTask.IsInProgress = false;
    }
    //
    private async Task CheckTpmAsync()
    {
        var tpmTask = GetTaskViewModel("CheckTpmStatus");
        tpmTask.IsEnabled = false; // Disable button immediately
        tpmTask.IsInProgress = true;
        NotifyTaskCommand("CheckTpmStatus"); // Notify CanExecute

        try
        {
            PowerShellResult psResult = await _workPrepTaskService.GetTpmStatusAsync();

            if (psResult.ExitCode != 0)
            {
                tpmTask.Output = "Error on TPM access";
                await SaveTaskItem("CheckTpmStatus", "Failed", tpmTask.Output);
            }
            else
            {
                var tpmOutput = psResult.Output?.Trim().Replace("\r\n", "\n").Replace("\r", "\n");

                if (tpmOutput != null)
                {
                    if (tpmOutput.Equals("True", StringComparison.OrdinalIgnoreCase))
                    {
                        tpmTask.Output = "TPM enabled";
                        await SaveTaskItem("CheckTpmStatus", "Done", tpmTask.Output);
                    }
                    else
                    {
                        tpmTask.Output = "TPM not enabled";
                        await SaveTaskItem("CheckTpmStatus", "Failed", tpmTask.Output);
                    }
                }
                else
                {
                    tpmTask.Output = "Error checking TPM.";
                    await SaveTaskItem("CheckTpmStatus", "Failed", tpmTask.Output);
                }
            }

            await RefreshTaskAsync("CheckTpmStatus"); // Update CanExecute after UI changes
        }
        catch (Exception ex)
        {
            tpmTask.Output = $"Error checking TPM: {ex.Message}";
            await SaveTaskItem("CheckTpmStatus", "Error", tpmTask.Output);
            await RefreshTaskAsync("CheckTpmStatus");
            Debug.WriteLine($"Error checking TPM: {ex.Message}");
        }
        tpmTask.IsInProgress = false;
    }

    private async Task CheckBIOSAsync()
    {
        var biosTask = GetTaskViewModel("CheckBIOSMode");
        biosTask.IsEnabled = false;
        biosTask.IsInProgress = true;
        NotifyTaskCommand("CheckBIOSMode");

        try
        {
            PowerShellResult psResult = await _workPrepTaskService.GetBiosModeAsync();               
            if (psResult.ExitCode != 0)
            {
                biosTask.Output = $"PowerShell Error: {psResult.Error}";
                await SaveTaskItem("CheckBIOSMode", "Failed", biosTask.Output);
            }
            else
            {
                var biosOutput = psResult.Output?.Trim().Replace("\r\n", "\n").Replace("\r", "\n");

                if (biosOutput != null)
                {
                    if (biosOutput.Equals("GPT", StringComparison.OrdinalIgnoreCase))
                    {
                        biosTask.Output = "UEFI";
                        await SaveTaskItem("CheckBIOSMode", "Done", biosTask.Output);
                    }
                    else
                    {
                        biosTask.Output = "Legacy";
                        await SaveTaskItem("CheckBIOSMode", "Failed", biosTask.Output);
                    }
                }
                else
                {
                    biosTask.Output = "Error checking BIOS.";
                    await SaveTaskItem("CheckBIOSMode", "Failed", biosTask.Output);
                }
            }

            await RefreshTaskAsync("CheckBIOSMode");
        }
        catch (Exception ex)
        {
            biosTask.Output = $"Error checking BIOS: {ex.Message}";
            await SaveTaskItem("CheckBIOSMode", "Error", biosTask.Output);
            await RefreshTaskAsync("CheckBIOSMode");
        }
        biosTask.IsInProgress = false;
    }

    private async Task CheckSleepAsync()
    {
        var sleepTask = GetTaskViewModel("CheckSleepSetting");
        sleepTask.IsEnabled = false;
        sleepTask.IsInProgress = true;
        NotifyTaskCommand("CheckSleepSetting");

        try
        {
            PowerShellResult psResult = await _workPrepTaskService.GetSleepSettingAsync();

            if (psResult.ExitCode != 0)
            {
                sleepTask.Output = $"PowerShell Error: {psResult.Error}";
                await SaveTaskItem("CheckSleepSetting", "Failed", sleepTask.Output);
            }
            else
            {
                var sleepOutput = psResult.Output?.Trim().Replace("\r\n", "\n").Replace("\r", "\n");

                if (sleepOutput != null)
                {
                    sleepOutput = sleepOutput.Substring(sleepOutput.Length - 10);

                    if (sleepOutput.Equals("0x00000000", StringComparison.OrdinalIgnoreCase))
                    {
                        sleepTask.Output = "Hibernate turned off";
                        await SaveTaskItem("CheckSleepSetting", "Done", sleepTask.Output);
                    }
                    else
                    {
                        sleepTask.Output = "Hibernate is turned on";
                        await SaveTaskItem("CheckSleepSetting", "Failed", sleepTask.Output);
                    }
                }
                else
                {
                    sleepTask.Output = "Error checking Sleep Setting.";
                    await SaveTaskItem("CheckSleepSetting", "Failed", sleepTask.Output);
                }
            }

            await RefreshTaskAsync("CheckSleepSetting");
        }
        catch (Exception ex)
        {
            sleepTask.Output = $"Error checking Sleep Setting: {ex.Message}";
            await SaveTaskItem("CheckSleepSetting", "Error", sleepTask.Output);
            await RefreshTaskAsync("CheckSleepSetting");
        }
        sleepTask.IsInProgress = false;
    }

    private async Task DeleteAdminAsync()
    {
        var deleteAdminTask = GetTaskViewModel("DeleteLocalAdmin");
        deleteAdminTask.IsEnabled = false;
        deleteAdminTask.IsInProgress = true;
        NotifyTaskCommand("DeleteLocalAdmin");

        try
        {
            PowerShellResult psResult = await _workPrepTaskService.DeleteAdminAsync();

            if ((psResult.ExitCode != 0) && (psResult.ExitCode != 2))
            {
                deleteAdminTask.Output = $"PowerShell Error: {psResult.Error}";
                await SaveTaskItem("DeleteLocalAdmin", "Failed", deleteAdminTask.Output);
            }
            else if (psResult.ExitCode == 2)
            {
                deleteAdminTask.Output = "User not exists";
                await SaveTaskItem("DeleteLocalAdmin", "Done", deleteAdminTask.Output);

            }
            else
            {
                deleteAdminTask.Output = psResult.Output.Trim();
                await SaveTaskItem("DeleteLocalAdmin", "Done", deleteAdminTask.Output);
            }

            await RefreshTaskAsync("DeleteLocalAdmin");
        }
        catch (Exception ex)
        {
            deleteAdminTask.Output = $"Error deleting local admin: {ex.Message}";
            await SaveTaskItem("DeleteLocalAdmin", "Error", deleteAdminTask.Output);
            await RefreshTaskAsync("DeleteLocalAdmin");
        }
        deleteAdminTask.IsInProgress = false;
    }

    private async Task AddTechAsync()
    {
        var addTechTask = GetTaskViewModel("AddTech");
        addTechTask.IsEnabled = false;
        addTechTask.IsInProgress = true;
        NotifyTaskCommand("AddTech");

        try
        {
            PowerShellResult psResult = await _workPrepTaskService.AddTechAsync();               
            if (psResult.ExitCode == -1)
            {
                addTechTask.Output = $"Error raised when executing commands: {psResult.Error}";
                await SaveTaskItem("AddTech", "Failed", addTechTask.Output);
            }
            else if (psResult.ExitCode != 0)
            {
                addTechTask.Output = $"Error raised when executing commands:{psResult.Error}{psResult.ExitCode}";
                await SaveTaskItem("AddTech", "Failed", addTechTask.Output);
            }
            else if (psResult.ExitCode == 0 && psResult.Output=="False")
            {
                addTechTask.Output = "Error in contacting DC. Please rejoin PC to domain";
                await SaveTaskItem("AddTech", "Failed", addTechTask.Output);
            }
            else
            {
                addTechTask.Output = "Technicians added";
                await SaveTaskItem("AddTech", "Done", addTechTask.Output);                        
            }
          
            await RefreshTaskAsync("AddTech"); // Update CanExecute after UI changes
        }
        catch (Exception ex)
        {
            addTechTask.Output = $"Error adding technicians: {ex.Message}";
            await SaveTaskItem("AddTech", "Error", addTechTask.Output);
            await RefreshTaskAsync("AddTech");

        }
        //
        addTechTask.IsInProgress = false;
    }

    private async Task AddUserAsync()//TO-DO further need to add check if added after adding tech.
    {
        var addUserTask = GetTaskViewModel("AddUser");
        addUserTask.IsEnabled = false;
        addUserTask.IsInProgress = true;
        NotifyTaskCommand("AddUser");
        
        List<string> finalUsernamesL = new List<string> { };
        string[] finalUsernames;
        var validationError = _validationService.ValidateUsernames(Usernames);

        if (validationError != null)
        {
            addUserTask.Output = validationError;
            await SaveTaskItem("AddUser", "Failed", addUserTask.Output);
            addUserTask.IsEnabled = true; // Re-enable button on error
            await RefreshTaskAsync("AddUser"); // Update CanExecute after UI changes
        }
        else
        {
            var trimmedUsernames = Usernames!.Trim();
            var usernamesStrA = trimmedUsernames.Split(',');
            foreach (var username in usernamesStrA)
            {
                var trimmedUsername = username.Trim();
                // Process each trimmed username (e.g., add to administrators)
                finalUsernamesL.Add(trimmedUsername);
            }
            finalUsernames = [.. finalUsernamesL];

            try
            {
                PowerShellResult psResult = await _workPrepTaskService.AddUserAsync(finalUsernames); // Use properties
              
                if (psResult.ExitCode == 9)//result of initial user exists also network
                {
                    addUserTask.Output = psResult.Error + "999999";
                    await SaveTaskItem("AddUser", "Failed", addUserTask.Output);
                  
                }                            
                else if (psResult.ExitCode == -1)
                {
                    addUserTask.Output = $"Error raised when executing commands-1: {psResult.Error}";
                    await SaveTaskItem("AddUser", "Failed", addUserTask.Output);
                    
                }
                else if (psResult.ExitCode != 0)
                {
                    addUserTask.Output = $"Error raised when executing commands:{psResult.Error}{psResult.ExitCode}";
                    await SaveTaskItem("AddUser", "Failed", addUserTask.Output);
                }
                else if (psResult.ExitCode == 0 && psResult.Output == "False")
                {
                    addUserTask.Output = "Error in contacting DC. Please rejoin PC to domain";
                    await SaveTaskItem("AddUser", "Failed", addUserTask.Output);
                }
                else
                {
                    addUserTask.Output = "Users added";
                    await SaveTaskItem("AddUser", "Done", addUserTask.Output);
                }
                await RefreshTaskAsync("AddUser"); // Update CanExecute after UI changes
            }
            catch (Exception ex)
            {
                addUserTask.Output = $"Error adding users catch: {ex.Message}";
                await SaveTaskItem("AddUser", "Error", addUserTask.Output);
                await RefreshTaskAsync("AddUser");

            }
            //

        }

        addUserTask.IsInProgress = false;
    }

    private async Task UntickIPv6Async()
    {
        var untickTask = GetTaskViewModel("UntickIPv6");
        untickTask.IsEnabled = false;
        untickTask.IsInProgress = true;
        NotifyTaskCommand("UntickIPv6");

        try
        {
            PowerShellResult psResult = await _workPrepTaskService.UntickIPv6Async();

            if (psResult.ExitCode != 0)
            {
                untickTask.Output = "Failed";
                await SaveTaskItem("UntickIPv6", "Failed", untickTask.Output);
            }
            else
            {
                untickTask.Output = psResult.Output;
                await SaveTaskItem("UntickIPv6", "Done", untickTask.Output);
            }

            await RefreshTaskAsync("UntickIPv6");
        }
        catch (Exception ex)
        {
            untickTask.Output = $"Error unticking IPv6: {ex.Message}";
            await SaveTaskItem("UntickIPv6", "Error", untickTask.Output);
            await RefreshTaskAsync("UntickIPv6");
        }
        untickTask.IsInProgress = false;
    }

    private async Task SetTRLAsync()
    {
        var trlTask = GetTaskViewModel("SetTRL");
        trlTask.IsEnabled = false;
        trlTask.IsInProgress = true;
        NotifyTaskCommand("SetTRL");

        try
        {
            PowerShellResult psResult = await _workPrepTaskService.SetTrlAsync();

            if (psResult.ExitCode != 0)
            {
                trlTask.Output = "Failed";
                await SaveTaskItem("SetTRL", "Failed", trlTask.Output);
            }
            else
            {
                trlTask.Output = "Done";
                await SaveTaskItem("SetTRL", "Done", trlTask.Output);
            }

            await RefreshTaskAsync("SetTRL");
        }
        catch (Exception ex)
        {
            trlTask.Output = $"Error setting Time, Region, Language: {ex.Message}";
            await SaveTaskItem("SetTRL", "Error", trlTask.Output);
            await RefreshTaskAsync("SetTRL");
        }
        trlTask.IsInProgress = false;
    }

    private async Task InstallECAsync(PasswordBox passwordBox)
    {
        var installTask = GetTaskViewModel("InstallEC");
        installTask.IsEnabled = false;
        installTask.IsInProgress = true;
        NotifyTaskCommand("InstallEC");
        //
        // Get the password from the PasswordBox
        SecureString password = _passwordService.GetSecurePassword(passwordBox);
        // Debugging: Check if the SecureString is null (empty PasswordBox)
        if (password == null || password.Length == 0)
        {
            Debug.WriteLine("PasswordBox is empty or null.");
            installTask.Output = "Please make sure you choose an EC Agent and fill all the fields";
            await SaveTaskItem("InstallEC", "Failed", installTask.Output);
            installTask.IsEnabled = true;
            await RefreshTaskAsync("InstallEC");
            installTask.IsInProgress = false;
            return;
        }           

        if (string.IsNullOrEmpty(SelectedAppName) || string.IsNullOrEmpty(Username))
        {
            installTask.Output = "Please make sure you choose an EC Agent and fill all the fields";
            await SaveTaskItem("InstallEC", "Failed", installTask.Output);
            installTask.IsEnabled = true;
            await RefreshTaskAsync("InstallEC");
            installTask.IsInProgress = false;
            return;
        }

        var msiFilePath = "";

        msiFilePath = SelectedAppName switch
        {
            "Local Office EC Agent Installer" => @"\\haz-fs\ClientApplications\Departments\IT\Software\Desktop Central Agent\LocalOffice_Agent.exe",
            "Harbor EC Agent Installer" => @"\\haz-fs\ClientApplications\Departments\IT\Software\Desktop Central Agent\HRBRDKTPCDP_Agent.exe",
            "LAM 13 EC Agent Installer" => @"\\haz-fs\ClientApplications\Departments\IT\Software\Desktop Central Agent\LAM13DKTPCDP_Agent.exe",
            "LAM 75 EC Agent Installer" => @"\\haz-fs\ClientApplications\Departments\IT\Software\Desktop Central Agent\LAM75DKTPCDP_Agent.exe",
            "ZHD 21 EC Agent Installer" => @"\\haz-fs\ClientApplications\Departments\IT\Software\Desktop Central Agent\ZHD21DKTPCDP_Agent.exe",
            "LAM 22 EC Agent Installer" => @"\\haz-fs\ClientApplications\Departments\IT\Software\Desktop Central Agent\LAM22DKTPCDP_Agent.exe",
            _ => string.Empty,// Handle the default case, if needed.
        };
        if (string.IsNullOrEmpty(msiFilePath))
        {
            installTask.Output = "Path for EC Agent not found.";
            await SaveTaskItem("InstallEC", "Failed", installTask.Output);
            installTask.IsEnabled = true;
            await RefreshTaskAsync("InstallEC");
            installTask.IsInProgress = false;
            return;
        }

        try
        {
            var domainName = "dragon";
            PowerShellResult psResult = await _workPrepTaskService.InstallEcAsync(msiFilePath, domainName, Username, password); // Use properties

            // Clear the PasswordBox
            _passwordService.ClearPassword(passwordBox);

            if (psResult.ExitCode != 0)
            {
                installTask.Output = $"PowerShell Error: {psResult.Error}";
                await SaveTaskItem("InstallEC", "Failed", installTask.Output);
            }
            else
            {
                Expander5 = false;
                installTask.Output = psResult.Output;
                await SaveTaskItem("InstallEC", "Done", installTask.Output);
            }

            await RefreshTaskAsync("InstallEC");
        }
        catch (Exception ex)
        {
            installTask.Output = $"Error installing EC Agent: {ex.Message}";
            await SaveTaskItem("InstallEC", "Error", installTask.Output);
            await RefreshTaskAsync("InstallEC");
        }
        installTask.IsInProgress = false;
    }

    private async Task CorrectOUAsync()
    {
        var correctOuTask = GetTaskViewModel("CorrectOU");
        correctOuTask.IsEnabled = false;
        correctOuTask.IsInProgress = true;
        NotifyTaskCommand("CorrectOU");
        ///
        ///
        var validationError = _validationService.ValidateCorrectOuRequest(RequestNumber, SelectedTechName);
        if (validationError != null)
        {
            correctOuTask.Output = validationError;
            await SaveTaskItem("CorrectOU", "Failed", correctOuTask.Output);
            correctOuTask.IsEnabled = true;
            await RefreshTaskAsync("CorrectOU");
            correctOuTask.IsInProgress = false;
            return;
        }

        var requestNumber = RequestNumber ?? string.Empty;
        var selectedTech = SelectedTechName ?? string.Empty;
        var pcName = SystemInfo?.PCName ?? string.Empty;
        var apiResult = await _workPrepApiService.CreateCorrectOuTaskAsync(requestNumber, selectedTech, pcName);

        correctOuTask.Output = apiResult.Message;
        await SaveTaskItem("CorrectOU", apiResult.IsSuccess ? "Done" : "Failed", correctOuTask.Output);
        if (!apiResult.IsSuccess)
        {
            correctOuTask.IsEnabled = true;
        }

        correctOuTask.IsInProgress = false;
        await RefreshTaskAsync("CorrectOU");

    }

    private async Task CorrectECAsync()
    {
        var correctEcTask = GetTaskViewModel("CorrectEC");
        correctEcTask.IsEnabled = false;
        correctEcTask.IsInProgress = true;
        NotifyTaskCommand("CorrectEC");
        ///
        ///
        var validationError = _validationService.ValidateCorrectEcRequest(RequestNumber1, SelectedEngName, SelectedECLocName);
        if (validationError != null)
        {
            correctEcTask.Output = validationError;
            await SaveTaskItem("CorrectEC", "Failed", correctEcTask.Output);
            correctEcTask.IsEnabled = true;
            await RefreshTaskAsync("CorrectEC");
            correctEcTask.IsInProgress = false;
            return;
        }

        var requestNumber = RequestNumber1 ?? string.Empty;
        var selectedEng = SelectedEngName ?? string.Empty;
        var selectedLoc = SelectedECLocName ?? string.Empty;
        var pcName = SystemInfo?.PCName ?? string.Empty;
        var apiResult = await _workPrepApiService.CreateCorrectEcTaskAsync(requestNumber, selectedEng, selectedLoc, pcName);

        correctEcTask.Output = apiResult.Message;
        await SaveTaskItem("CorrectEC", apiResult.IsSuccess ? "Done" : "Failed", correctEcTask.Output);
        if (!apiResult.IsSuccess)
        {
            correctEcTask.IsEnabled = true;
        }

        correctEcTask.IsInProgress = false;
        await RefreshTaskAsync("CorrectEC");

    }

    private async Task CheckAppsAsync()
    {
        var checkAppsTask = GetTaskViewModel("CheckApps");
        checkAppsTask.IsEnabled = false;
        checkAppsTask.IsInProgress = true;
        NotifyTaskCommand("CheckApps");

        try
        {
            PowerShellResult psResult = await _workPrepTaskService.CheckAppsAsync();

            if (psResult.Output != "")
            {
                checkAppsTask.Output = psResult.Output + " missing";
                await SaveTaskItem("CheckApps", "Failed", checkAppsTask.Output);
            }
            else
            {
                checkAppsTask.Output = "All required agents are installed";
                await SaveTaskItem("CheckApps", "Done", checkAppsTask.Output);
            }

            await RefreshTaskAsync("CheckApps");
        }
        catch (Exception ex)
        {
            checkAppsTask.Output = $"Error checking Apps: {ex.Message}";
            await SaveTaskItem("CheckApps", "Error", checkAppsTask.Output);
            await RefreshTaskAsync("CheckApps");
        }
        checkAppsTask.IsInProgress = false;
    }

    private async Task SaveTaskItem(string functionName, string status, string result)
    {
        try
        {
            var existingTask = await _taskRepository.GetTaskAsync(functionName);
          
            if (existingTask != null)
            {
                Debug.WriteLine("Updating existing task");
                // Update existing task
                existingTask.TaskStatus = status;
                existingTask.TaskOutput = result;
                await _taskRepository.UpdateTaskAsync(existingTask);
            }
            else
            {
                Debug.WriteLine("Adding new task");
                // Add new task
                var taskItem = new TaskItem
                {
                    TaskName = functionName,
                    TaskStatus = status,
                    TaskOutput = result,
                };
                await _taskRepository.AddTaskAsync(taskItem);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error saving task item: {ex.Message}");
        }
    }

    //to reset asset task
    private async Task DeleteTaskItem(string functionName)
    {
        try
        {
            await _taskRepository.ResetTaskAsync(functionName);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error saving task item: {ex.Message}");
        }
    }
    //end to reset asset tag
    //to update asset in db
    private async Task UpdateAssetItem(string assetitem)
    {
        try
        {
            await _taskRepository.UpdateSystemInfoSingleAsync(assetitem);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error saving task item: {ex.Message}");
        }
    }
    //end to update asset in db
    public void UpdateDateTime()
    {
        CurrentDateTime = "Last update: " + DateTime.Now.ToString("G");
    }
}
