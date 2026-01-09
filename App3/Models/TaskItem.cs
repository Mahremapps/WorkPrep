using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App3.Models;

public class TaskItem
{
    public int Id
    {
        get; set;
    }
    public required string TaskName
    {
        get; set;
    } // e.g., "GetOSVersion", "TPMCheck"
    public required string TaskStatus
    {
        get; set;
    } // "Pending", "Completed", "Failed"
    public required string TaskOutput
    {
        get; set;
    } // Output of the task
}
