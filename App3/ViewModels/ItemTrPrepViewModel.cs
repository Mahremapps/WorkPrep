using System.Collections.ObjectModel;
using System.Diagnostics;
using App3.Helpers;
using App3.Models;
using App3.Services;
using App3.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Dispatching;

namespace App3.ViewModels;

public partial class ItemTrPrepViewModel : ObservableRecipient
{
    public ObservableCollection<ItemTrPrepModel> Emails { get; } = [];
    //for getting data from db
    private readonly TaskRepository _taskRepository;

    [ObservableProperty]
    private DynamicItem _dynamicItem;
    [ObservableProperty]
    private SystemInfoItem _systemInfo;
    private readonly DispatcherQueue _dispatcherQueue;
    //
    [ObservableProperty]
    private double taskIProgress;
    [ObservableProperty]
    private string? assetStatus;

    [ObservableProperty]
    private bool isButtonEnabledITR = true; // for itr report

    [ObservableProperty]
    private bool firstCheckBox; // for itr report
    [ObservableProperty]
    private bool secondCheckBox;
    [ObservableProperty]
    private bool thirdCheckBox;
    [ObservableProperty]
    private bool forthCheckBox;
    [ObservableProperty]
    private bool fifthCheckBox;
    [ObservableProperty]
    private bool sixthCheckBox;
    [ObservableProperty]
    private string? requestNumber; // for itr report
    [ObservableProperty]
    private string? itemFrom; // 
    [ObservableProperty]
    private string? itemTo; // 
    [ObservableProperty]
    private string? originator; // 
    [ObservableProperty]
    private string? pCAssetTag; //
    [ObservableProperty]
    private string? selectedRamType;
    public ObservableCollection<string> RamTypes
    {
        get;
    } =
        [
            "DDR3",
            "DDR4",
            "DDR5"
        ];
    [ObservableProperty]
    private string? monitorModel;
    [ObservableProperty]
    private string? monitorAT;
    [ObservableProperty]
    private string? monitorSN;
    [ObservableProperty]
    private string? uPSModel;
    [ObservableProperty]
    private string? notesComment;
    [ObservableProperty]
    private string? uPSAT;
    [ObservableProperty]
    private string? uPSSN;
    [ObservableProperty]
    private string? consumablesName;

    private readonly ITReportTask _iTReportTask;

    public ItemTrPrepViewModel(TaskRepository taskRepository, DynamicItem dynamicItem)
    {

        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();

        _taskRepository = taskRepository;
        _dynamicItem = dynamicItem;
        if (taskRepository == null)
        {
            // Handle the error (e.g., log, show a message)
            Debug.WriteLine("TaskRepository service not found.");
            return; // Or throw an exception
        }
        dynamicItem.DynamicAsset = _taskRepository.GetSystemInfoAsync().Result.Asset;
        LoadSystemInfoAsync().Wait(); // Load system info
        AddEmail();

        //for report
        _iTReportTask = new ITReportTask();
        ITReportCommand = new RelayCommand(async () => await ITReportAsync(), () => IsButtonEnabledITR);
        //end for report
    }
    public IRelayCommand ITReportCommand
    {
        get;
    }
    [RelayCommand]
    private void AddEmail()
    {
        Emails.Add(new ItemTrPrepModel { EmailName = "", EmailQuantity= "" });
        Debug.WriteLine($"Email added. Count: {Emails.Count}");
    }

    [RelayCommand]
    private Task RemoveEmail(ItemTrPrepModel emailToRemove)
    {

        if (emailToRemove != null)
        {
            Emails.Remove(emailToRemove);
            Debug.WriteLine($"Email removed: {emailToRemove.EmailName}. Count: {Emails.Count}");
        }

        return Task.CompletedTask;
    }
    public async Task LoadSystemInfoAsync()
    {
        SystemInfo = await _taskRepository.GetSystemInfoAsync();
        DynamicItem.DynamicAsset = SystemInfo.Asset;
    }
    
    //for itreport
    private async Task ITReportAsync()
    {
        IsButtonEnabledITR = false;

        ITReportCommand.NotifyCanExecuteChanged();
        
        var todept = ItemTo ?? "";
        var fromdept = ItemFrom ?? "";
        var reqnumtest = RequestNumber ?? "";
        var originator = Originator ?? "";
        var notecomment = NotesComment ?? "";
        var pcassettag = PCAssetTag ?? "";
        var monitormodel = MonitorModel ?? "";
        var monitorsn = MonitorSN ?? "";
        var monitorat = MonitorAT ?? "";
        var upsmodel = UPSModel ?? "";
        var upssn = UPSSN ?? "";
        var upsat = UPSAT ?? "";

        var ramsel = "";

        ramsel = SelectedRamType switch
        {
            "DDR3" => "DDR3",
            "DDR4" => "DDR4",
            "DDR5" => "DDR5",
            _ => string.Empty,// Handle the default case, if needed.
        };
        var systeminfoline = SystemInfo.PCModel + " " + SystemInfo.CPU + " " + SystemInfo.SSD + " " + SystemInfo.RAM + " " + ramsel;
        //predefined Options and subs
        var newDict = new Dictionary<string, string[]>();
        var tickeddict = new Dictionary<string, string[]>
            {
                { "FirstCheckbox", new[] { reqnumtest, todept, fromdept, originator } },
                { "SecondCheckbox", new[] { systeminfoline, pcassettag +"\n"+ SystemInfo.SerialNumber} },
                { "ThirdCheckbox", new[] { monitormodel, monitorsn +"\n"+ monitorat } },
                { "ForthCheckbox", new[] { upsmodel, upssn + "\n" + upsat } }
            };
        
        // Explicit checkbox → key mapping
        var checkboxMap = new List<(bool IsChecked, string Key)>
                {
                    (SecondCheckBox, "SecondCheckbox"),
                    (ThirdCheckBox, "ThirdCheckbox"),
                    (ForthCheckBox, "ForthCheckbox"),
                };
        //end predefined options and subs
        newDict.Add("FirstCheckbox", tickeddict["FirstCheckbox"]);

        //Collecting data
        foreach (var (isChecked, key) in checkboxMap)
        {
            if (isChecked && tickeddict.ContainsKey(key))
            {
                newDict.Add(key, tickeddict[key]);
            }
        }
        //end collecting data
        //test consumables
        if (FifthCheckBox)
        {
            var index = 1;
            var constest = "";
            foreach (var item in Emails)
            {
                var name = item.EmailName ?? "";
                var value = item.EmailQuantity.Trim() ?? "";

                constest += name + "++" + value;
                var key = $"Item{index}"; // dynamic key: Item1, Item2, Item3...

                newDict[key] = [name, value]; // add to dictionary
                index++;
                // Add this to Word, PDF, CSV, etc.
            }
        }
        
        //end test consumables

        try
        {
            
            ITReportResult psResult = await _iTReportTask.RunAsync(SystemInfo, newDict,notecomment);

            _dispatcherQueue.TryEnqueue(async () =>
            {
                if (psResult.ExitCode != 0)
                {                    
                    IsButtonEnabledITR = true;
                }
                else
                {                   
                    IsButtonEnabledITR = true;
                }

                ITReportCommand.NotifyCanExecuteChanged();
            });
        }
        catch (Exception)
        {
            _ = _dispatcherQueue.TryEnqueue(() =>
            {
                IsButtonEnabledITR = true;
                ITReportCommand.NotifyCanExecuteChanged();
            });
        }
       
    }
    //end for itreport
}
