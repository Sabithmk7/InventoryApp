using InventoryManagement.Shared.Models.DTOs;
using System;
using System.Threading.Tasks;

namespace InventoryManagement.API.Interfaces
{
    public interface IPurchaseService
    {
        Task<PagedResult<PurchaseListDto>> GetPurchasesAsync(int page, int pageSize, string? search);
        Task<PurchaseDto?> GetPurchaseByIdAsync(Guid id);
        Task<Guid> SaveOrUpdatePurchaseAsync(PurchaseDto dto, Guid userId);
        Task DeletePurchaseAsync(Guid id);
    }
}
