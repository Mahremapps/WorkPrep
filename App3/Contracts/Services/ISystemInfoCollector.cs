using App3.Models;
using System.Threading.Tasks;

namespace App3.Contracts.Services;

public interface ISystemInfoCollector
{
    Task<SystemInfoItem?> CollectAsync();
}
