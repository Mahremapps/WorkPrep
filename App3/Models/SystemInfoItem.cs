using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace App3.Models;

public partial class SystemInfoItem: ObservableObject
{
    public int Id
    {
        get; set;
    }
    public string? PCName
    {
        get; set;
    }
    public string? PCModel
    {
        get; set;
    }
    public string? SerialNumber
    {
        get; set;
    }
    public string? CPU
    {
        get; set;
    }
    public string? RAM
    {
        get; set;
    }
    public string? SSD
    {
        get; set;
    }
    public string? OSVersion
    {
        get; set;
    }
    public string? OSVersionNumber
    {
        get; set;
    }
    public string? SSDModel
    {
        get; set;
    } 
    public string? SSDSize
    {
        get; set;
    } 
    public string? PCDomain
    {
        get; set;
    }
    public string? PCManufacturer
    {
        get; set;
    }
    public string? Asset
    {
        get; set;
    }

}
