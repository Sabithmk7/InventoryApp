using InventoryManagement.Shared.Models;
using InventoryManagement.Shared.Models.DTOs;
using Refit;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InventoryManagement.Web.Services.Interfaces
{
    public interface ISettingsApi
    {
        [Get("/api/settings/numbering")]
        Task<ServiceResponse<List<NumberingSetupDto>>> GetNumberingSetupsAsync();

        [Post("/api/settings/numbering")]
        Task<ServiceResponse<object>> SaveNumberingSetupAsync([Body] NumberingSetupDto dto);
    }
}
