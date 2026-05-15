using InventoryManagement.Shared.Models;
using InventoryManagement.Shared.Models.DTOs;
using Refit;
using System;
using System.Threading.Tasks;

namespace InventoryManagement.Web.Services.Interfaces
{
    public interface ISalesApi
    {
        [Get("/api/sales")]
        Task<ServiceResponse<PagedResult<InvoiceListDto>>> GetInvoicesAsync(int page = 1, int pageSize = 10, string? search = null);

        [Get("/api/sales/{id}")]
        Task<ServiceResponse<InvoiceDto>> GetInvoiceByIdAsync(Guid id);

        [Post("/api/sales/save")]
        Task<ServiceResponse<Guid>> SaveOrUpdateInvoiceAsync([Body] InvoiceDto dto);

        [Delete("/api/sales/{id}")]
        Task<ServiceResponse<object>> DeleteInvoiceAsync(Guid id);
    }
}
