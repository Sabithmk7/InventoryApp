using InventoryManagement.Shared.Models.DTOs;
using System;
using System.Threading.Tasks;

namespace InventoryManagement.API.Interfaces
{
    public interface IInvoiceService
    {
        Task<PagedResult<InvoiceListDto>> GetInvoicesAsync(int page, int pageSize, string? search);
        Task<InvoiceDto?> GetInvoiceByIdAsync(Guid id);
        Task<Guid> SaveOrUpdateInvoiceAsync(InvoiceDto dto, Guid userId);
        Task DeleteInvoiceAsync(Guid id);
    }
}
