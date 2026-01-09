using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml;

namespace App3.Helpers;

public class ITReportResult
{
    public string Output
    {
        get; set;
    }
    public string Error
    {
        get; set;
    }
    public int ExitCode
    {
        get; set;
    }
}

public class ITReportHelper
{
    public List<(string TaskName, string Status, string Note)> dTasks;
    public Models.SystemInfoItem systemInfoR;        
    public string todoList = "• Add the Asset tag in BIOS (if feasible)\n• Deploy the latest BIOS firmware\n• Ensure that all drivers are installed \n\t (Tip: Dell Command Update might be helpful to deploy the latest drivers)\nNetwork Team has requested to uninstall the Dell Command Update once drivers updated\n• Deploy all the missing patches/updates for the workstation on EC\n• Stick the label with hostname & Asset tag for the PC, monitor, UPS\n• Ensure to delete all temporary files (software, drivers) saved on the local drive(s)\n• Ensure that EC is running and it’s up to date (for a test, connect to the machine remotely through EC)";
    public string todoListUser = "1) Login to the end-user’s domain account\n2) Run the GPO update and reboot the machine\n3) Configure the MS Outlook & Skype for Business\n4) Connect/configure the local/network printers\n5) Ensure that the local & network drives are on the place\n6) Set the MS Outlook as a default mail application (Control Panel\\All Control Panel Items\\Default Programs\\Set your default programs)";            
    public string todoTips = "• coordinate with Mohammad AlNahhas/Ahmed Quddoos if it is related to Endpoint Central\n• coordinate with Ahmed Quddoos/Paul Monroy if it is related to SentinelOne \n• coordinate with Aissa Boudis if it is related to FortiClient \n• coordinate with Ahmed AlZarooni if it is related to FortiNAC";
    

    public async Task<ITReportResult> RunITReportCommandAsync(Models.SystemInfoItem systemInfo, Dictionary<string, string[]> newDict, string notescomment)
    {
        ITReportResult result = new ITReportResult();

        try
        {
            var outputPath = await GetSaveFilePathAsync();
            if (string.IsNullOrEmpty(outputPath))
            {
                result.Error = "Empty path";
                return result;
            }

            systemInfoR = systemInfo;
            
            //for header test
            // Dictionary< string, string> placeholders, List<string[]> tableData
            var placeholders = new Dictionary<string, string>
                {
            { "{{requestnumber}}", newDict["FirstCheckbox"][0] },
            { "{{fromdepartment}}", newDict["FirstCheckbox"][2]  },
            { "{{todepartment}}", newDict["FirstCheckbox"][1]  },
            { "{{prepdate}}", DateTime.Now.ToString("dd/MM/yyyy") },
            { "{{originator}}", newDict["FirstCheckbox"][3] },
            { "{{notescomments}}", notescomment },
                };
            //key can be removed
            if (newDict.ContainsKey("FirstCheckbox"))
            {
                newDict.Remove("FirstCheckbox");
            }
            //tst dict to string convert
            var tableData = new List<string[]>();

            var index = 1;
            foreach (var entry in newDict)
            {
                var serial = index.ToString();

                // Combine serial with the values from the dictionary
                var row = new[] { serial }.Concat(entry.Value).ToArray();

                tableData.Add(row);
                index++;
            }

            var templatePath = Path.Combine(AppContext.BaseDirectory, "Assets", "companyItemTransferTemplate.docx");
            //end for header test
           
            OpenWordDocument(templatePath, outputPath, placeholders,tableData);
            ShowSuccessMessage();

        }
        catch (Exception ex)
        {
            result.Error = $"Exceptio1n: {ex.Message}";
            result.ExitCode = -1; // Indicate an exception occurred
            ShowErrorMessage(result.Error);
        }

        return result;
    }
    private const string fileName = "ItemTransferReport.docx";
    private async Task<string> GetSaveFilePathAsync()
    {

        //get desktop path for current user
        var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        var filePath = Path.Combine(desktopPath,fileName);

        return filePath;

    }

    //
    private void OpenWordDocument(string templatePath, string outputPath, Dictionary<string, string> placeholders, List<string[]> tableData)
    {
        File.Copy(templatePath, outputPath, true);

        using var wordDoc = WordprocessingDocument.Open(outputPath, true);
        var body = wordDoc.MainDocumentPart.Document.Body;
        
        var paragraphs = body.Descendants<Paragraph>().ToList();

        foreach (var para in paragraphs)
        {
            foreach (var placeholder in placeholders)
            {
                if (!para.InnerText.Contains(placeholder.Key))
                    continue;

                var runsToRemove = para.Elements<Run>()
                    .Where(r => r.InnerText.Contains(placeholder.Key))
                    .ToList();

                foreach (var run in runsToRemove)
                {
                    var textElement = run.Elements<Text>().FirstOrDefault();
                    if (textElement == null)
                        continue;

                    // Extract the run's style
                    var runProps = run.Elements<RunProperties>().FirstOrDefault()?.CloneNode(true);

                    // Remove the old run
                    run.Remove();

                    // Split the replacement value by ". " and keep dot
                    var sentences = placeholder.Value
                        .Split(new[] { ". ", "\r\n", "\n","\r" }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .ToList();

                    for (int i = 0; i < sentences.Count; i++)
                    {
                        var text = new Text(sentences[i]/* + "."*/)
                        {
                            Space = SpaceProcessingModeValues.Preserve
                        };

                        var newRun = new Run(text);
                        if (runProps != null)
                            newRun.PrependChild(runProps.CloneNode(true)); // Apply original style

                        para.AppendChild(newRun);

                        if (i < sentences.Count - 1)
                        {
                            para.AppendChild(new Run(new Break()));
                        }
                    }

                    break; // Stop after first match per paragraph
                }
            }

        }
        ////////
        var tables = wordDoc.MainDocumentPart.Document.Body.Descendants<Table>().ToList();
        if (tables.Count < 2)
            throw new Exception("Less than 2 tables found.");
        //// === 2. Find first table and clone its last row ===
        var firstTable = tables[1]; // Index is 0-based
      
        
        if (firstTable == null) throw new Exception("No table found in template.");

        var sampleRow = firstTable.Elements<TableRow>().LastOrDefault();
        if (sampleRow == null) throw new Exception("No sample row to clone.");

        // Remove sample row if needed (optional)
        firstTable.RemoveChild(sampleRow);

        // Add new rows based on tableData

        foreach (var rowData in tableData)
        {
            var clonedRow = (TableRow)sampleRow.CloneNode(true); // clone with style
            var cells = clonedRow.Elements<TableCell>().ToList();
            for (int i = 0; i < rowData.Length && i < cells.Count; i++)
            {
                // Get first run or create one if missing
                var run = cells[i].Descendants<Run>().FirstOrDefault();
                if (run == null)
                {
                    run = new Run();
                    cells[i].AppendChild(new Paragraph(run)); // ensure at least one paragraph exists
                }

                run.RemoveAllChildren<Text>();
                run.RemoveAllChildren<Break>();

                var lines = rowData[i].Split('\n');
                for (var lineIndex = 0; lineIndex < lines.Length; lineIndex++)
                {
                    run.AppendChild(new Text(lines[lineIndex]) { Space = SpaceProcessingModeValues.Preserve });

                    if (lineIndex < lines.Length - 1)
                    {
                        run.AppendChild(new Break());
                    }
                }
            }

            firstTable.Append(clonedRow);
        }
        ///////////////////

        wordDoc.MainDocumentPart.Document.Save();
    }

    private void ShowSuccessMessage()
    {
        Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread().TryEnqueue(() =>
        {
            var dialog = new Microsoft.UI.Xaml.Controls.ContentDialog
            {
                Title = "Success",
                Content = "Item Transfer generated and saved in Desktop successfully!",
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

}