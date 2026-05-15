using InventoryManagement.Shared.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InventoryManagement.API.Interfaces
{
    public interface ISettingsService
    {
        Task<List<NumberingSetupDto>> GetNumberingSetupsAsync();
        Task SaveNumberingSetupAsync(NumberingSetupDto dto);
    }
}
