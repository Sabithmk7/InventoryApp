using InventoryManagement.Shared.Models;
using InventoryManagement.Shared.Models.DTOs;
using Refit;
using System;
using System.Threading.Tasks;

namespace InventoryManagement.Web.Services.Interfaces
{
    public interface IPurchaseApi
    {
        [Get("/api/purchases")]
        Task<ServiceResponse<PagedResult<PurchaseListDto>>> GetPurchasesAsync(int page = 1, int pageSize = 10, string? search = null);

        [Get("/api/purchases/{id}")]
        Task<ServiceResponse<PurchaseDto>> GetPurchaseByIdAsync(Guid id);

        [Post("/api/purchases/save")]
        Task<ServiceResponse<Guid>> SaveOrUpdatePurchaseAsync([Body] PurchaseDto dto);

        [Delete("/api/purchases/{id}")]
        Task<ServiceResponse<object>> DeletePurchaseAsync(Guid id);
    }
}
