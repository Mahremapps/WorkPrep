using System.Data.SqlTypes;
using System.Diagnostics;
using Windows.Storage.Pickers;
using Windows.Storage;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml;
using Microsoft.UI.Xaml;
using WinRT.Interop;
using DocumentFormat.OpenXml.Bibliography;

namespace App3.Helpers;

public class ReportResult
{
    public string? Output
    {
        get; set;
    }
    public string? Error
    {
        get; set;
    }
    public int ExitCode
    {
        get; set;
    }
}

public class ReportHelper
{
    public List<(string TaskName, string Status, string Note)> dTasks;
    public Models.SystemInfoItem? systemInfoR;
    public int totalTasks = 14;
    public string todoList = "• Deploy the latest BIOS firmware\n• Ensure that all drivers are installed \n\t (Tip: Dell Command Update might be helpful to deploy the latest drivers)\nNetwork Team has requested to uninstall the Dell Command Update once drivers updated\n• Deploy all the missing patches/updates for the workstation on EC\n• Stick the label with hostname & Asset tag for the PC, monitor, UPS\n• Ensure to delete all temporary files (software, drivers) saved on the local drive(s)\n• Ensure that EC is running and it’s up to date (for a test, connect to the machine remotely through EC)";
    public string todoListUser = "1) Login to the end-user’s domain account\n2) Run the GPO update and reboot the machine\n3) Configure the MS Outlook & Skype for Business\n4) Connect/configure the local/network printers\n5) Ensure that the local & network drives are on the place\n6) Set the MS Outlook as a default mail application (Control Panel\\All Control Panel Items\\Default Programs\\Set your default programs)";            
    public string todoTips = "• coordinate with Mohammad AlNahhas/Ahmed Quddoos if it is related to Endpoint Central\n• coordinate with Ahmed Quddoos/Paul Monroy if it is related to SentinelOne \n• coordinate with Aissa Boudis if it is related to FortiClient \n• coordinate with Ahmed AlZarooni if it is related to FortiNAC";
                    
                

    public async Task<ReportResult> RunReportCommandAsync(List<(string TaskName, string Status, string Note)> dynamicTasks, int count, Models.SystemInfoItem systemInfo)
    {
        ReportResult result = new ReportResult();

        try
        {
            var savePath = await GetSaveFilePathAsync();
            if (string.IsNullOrEmpty(savePath))
            {
                result.Error = "Empty path";
                return result;
            }

            //
            //
            dTasks = dynamicTasks;
            totalTasks = count;
            systemInfoR = systemInfo;
            CreateWordDocument(savePath);
            ShowSuccessMessage();

        }
        catch (Exception ex)
        {
            result.Error = $"Exception: {ex.Message}";
            result.ExitCode = -1; // Indicate an exception occurred
            ShowErrorMessage(result.Error);
        }

        return result;
    }
    private const string fileName = "TaskReport.docx";
    private async Task<string> GetSaveFilePathAsync()
    {

        //get desktop path for current user
        var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        var filePath = Path.Combine(desktopPath,fileName);

        return filePath;

    }

    //
    private void CreateWordDocument(string filePath)
    {
        using (WordprocessingDocument wordDoc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document))
        {
            MainDocumentPart mainPart = wordDoc.AddMainDocumentPart();
            mainPart.Document = new Document();
            Body body = mainPart.Document.AppendChild(new Body());

            body.Append(CreateParagraph("Task Report", 20, true));
            body.Append(CreateParagraph($"Generated Date: {DateTime.Now}", 10, false));
            body.Append(CreateHorizontalLine());
            body.Append(CreateParagraph("System Details:", 16, true));
            body.Append(CreateParagraph($"PC Name: {systemInfoR.PCName}\nPC Model: {systemInfoR.PCModel}\n{systemInfoR.SerialNumber}\nCPU: {systemInfoR.CPU}\n{systemInfoR.RAM}\n{systemInfoR.SSD}\n{systemInfoR.PCDomain}\n{systemInfoR.Asset}\nOS: {systemInfoR.OSVersion}", 10, false));
            body.Append(CreateHorizontalLine());
            if (dTasks.Count > 0)
            {
                body.Append(CreateParagraph("Failed Tasks Status:", 16, true));
                body.Append(CreateTaskTable());
            }
            else
            {
                body.Append(CreateParagraph("No Failed Tasks", 16, true));
            }
            //
            body.Append(CreateHorizontalLine());
            //
            var lefttasks = 14 - totalTasks;
            // Add To Do Lists            
            AddSimpleTodoList(body, todoList, lefttasks);
            AddSimpleTodoListUser(body, todoListUser);
            // Add Tips List
            body.Append(CreateParagraph("Tips:", 16, true));
            body.Append(CreateParagraph(todoTips, 10, false));

            //
            mainPart.Document.Save();
        }
    }

    private Paragraph CreateParagraph(string text, int fontSize, bool isBold)
    {
        Paragraph paragraph = new Paragraph();
        Run run = new Run();
        RunProperties runProperties = new RunProperties(
            new FontSize() { Val = (fontSize * 2).ToString() },
            new Bold() { Val = isBold ? OnOffValue.FromBoolean(true) : null }
        );
        run.AppendChild(runProperties);

        var lines = text.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            run.AppendChild(new Text(lines[i]));
            if (i < lines.Length - 1)
            {
                run.AppendChild(new Break());
            }
        }

        paragraph.AppendChild(run);
        return paragraph;
    }

    private Table CreateTaskTable()
    {
        Table table = new Table();
        TableProperties tblProps = new TableProperties(
            new TableBorders(
                new TopBorder() { Val = BorderValues.Single, Size = 12 },
                new BottomBorder() { Val = BorderValues.Single, Size = 12 },
                new LeftBorder() { Val = BorderValues.Single, Size = 12 },
                new RightBorder() { Val = BorderValues.Single, Size = 12 },
                new InsideHorizontalBorder() { Val = BorderValues.Single, Size = 12 },
                new InsideVerticalBorder() { Val = BorderValues.Single, Size = 12 }
            ),
            new TableCellMarginDefault(new TopMargin() {Width = "150", Type = TableWidthUnitValues.Dxa },
            new LeftMargin() { Width = "150", Type = TableWidthUnitValues.Dxa },
            new RightMargin() { Width = "150", Type = TableWidthUnitValues.Dxa },
            new BottomMargin() { Width = "150", Type = TableWidthUnitValues.Dxa }
            ),
            //
            // Set table width to 100% of the page width
    new TableWidth() { Type = TableWidthUnitValues.Pct, Width = "5000" },
    // Enable auto-fitting of columns based on content
    new TableLayout() { Type = TableLayoutValues.Autofit }
        //

        );
        table.AppendChild(tblProps);

        // Create TableGrid with *relative* width hints (experiment with these)
        TableGrid tblGrid = new TableGrid(
            new GridColumn() { Width = "1000" }, // Relative width for Task
            new GridColumn() { Width = "1000" }, // Relative width for Status
            new GridColumn() { Width = "3000" }  // Relative width for Note (giving it more weight)
        );
        table.AppendChild(tblGrid);



        TableRow headerRow = new TableRow();
        headerRow.Append(CreateTableCell("Task", true,"1000"));
        headerRow.Append(CreateTableCell("Status", true, "1000"));
        headerRow.Append(CreateTableCell("Note", true, "3000"));
        table.Append(headerRow);

  

        foreach (var task in dTasks)
        {
            TableRow row = new TableRow();
            row.Append(CreateTableCell(task.TaskName, false, "1000"));
            row.Append(CreateTableCell(task.Status, false, "1000"));
            row.Append(CreateTableCell(task.Note, false, "3000"));
            table.Append(row);
        }

        return table;
    }

    private TableCell CreateTableCell(string text, bool isBold, string width)
    {
        return new TableCell(
            new Paragraph(
                new Run(
                    new RunProperties(new Bold() { Val = isBold ? OnOffValue.FromBoolean(true) : null }),
                    new Text(text)
                )
            ),
            new TableCellProperties(new TableCellWidth() { Width = width, Type = TableWidthUnitValues.Auto })
        );
    }

    private void ShowSuccessMessage()
    {
        Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread().TryEnqueue(() =>
        {
            var dialog = new Microsoft.UI.Xaml.Controls.ContentDialog
            {
                Title = "Success",
                Content = "Word report generated and saved in Desktop successfully!",
                CloseButtonText = "OK",
                XamlRoot = App.MainWindow.Content.XamlRoot
            };
            _ = dialog.ShowAsync();
        });
    }
    //
    private void ShowErrorMessage(string errorMessage)
    {
        Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread().TryEnqueue(() =>
        {
            var dialog = new Microsoft.UI.Xaml.Controls.ContentDialog
            {
                Title = "Error",
                Content = errorMessage,
                CloseButtonText = "OK",
                XamlRoot = App.MainWindow.Content.XamlRoot
            };
            _ = dialog.ShowAsync();
        });
    }
    // Simple function to add a bulleted To Do List
    private void AddSimpleTodoList(Body body, string todoItems, int lefttasks)
    {
        if (lefttasks > 0)
        {
            
            todoItems = $"Please proceed with rest {lefttasks} task(s) and try to complete failed tasks\n" + todoItems;
        }
          

        body.Append(CreateParagraph("To Do List:", 16, true));
        body.Append(CreateParagraph(todoItems,10,false));      
    }
    private void AddSimpleTodoListUser(Body body, string todoItems)
    {
        body.Append(CreateParagraph("To Do List After Provisioning:", 16, true));
        body.Append(CreateParagraph(todoItems, 10, false));
        
    }
    //
    private Paragraph CreateHorizontalLine()
    {
        Paragraph paragraph = new Paragraph();

        // Paragraph Properties with Borders and Spacing
        ParagraphProperties paragraphProperties = new ParagraphProperties(
            new ParagraphBorders(
                new TopBorder() { Val = BorderValues.Single, Size = 4, Space = 1 },
                new BottomBorder() { Val = BorderValues.Single, Size = 4, Space = 1 },
                new LeftBorder() { Val = BorderValues.None },
                new RightBorder() { Val = BorderValues.None }
            ),
            new SpacingBetweenLines() { Before = "120", After = "120" }
        );

        // Paragraph-level Run Properties to set a small font size
        ParagraphPropertiesExtended paragraphPropertiesExtended = new ParagraphPropertiesExtended(
            new RunProperties(
                new FontSize() { Val = "2" } // 1-point font size
            )
        );

        paragraphProperties.Append(paragraphPropertiesExtended);
        paragraph.AppendChild(paragraphProperties);

        // Add an empty Run 
        Run run = new Run();
        run.AppendChild(new Text(""));
        paragraph.AppendChild(run);

        return paragraph;
    }

}