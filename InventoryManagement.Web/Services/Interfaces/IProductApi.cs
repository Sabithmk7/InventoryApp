using InventoryManagement.Shared.Models;
using InventoryManagement.Shared.Models.DTOs;
using Refit;

namespace InventoryManagement.Web.Services.Interfaces
{
    public interface IProductApi
    {
        [Get("/api/products")]
        Task<ServiceResponse<PagedResult<ProductListDto>>> GetProductsAsync(int page = 1, int pageSize = 10, string? search = null);

        [Get("/api/products/search-combinations")]
        Task<ServiceResponse<List<CombinationDto>>> SearchProductCombinationsAsync(string? search = null, bool favouritesOnly = false);

        [Get("/api/products/{id}")]
        Task<ServiceResponse<ProductCreateUpdateDto>> GetProductByIdAsync(Guid id);

        [Post("/api/products/save")]
        Task<ServiceResponse<Guid>> SaveOrUpdateProductAsync([Body] ProductCreateUpdateDto dto);

        [Post("/api/products/{id}/toggle-favourite")]
        Task<ServiceResponse<object>> ToggleFavouriteAsync(Guid id);

        [Post("/api/products/{id}/toggle-active")]
        Task<ServiceResponse<object>> ToggleActiveAsync(Guid id);

        [Get("/api/products/stock-transactions")]
        Task<ServiceResponse<PagedResult<StockTransactionDto>>> GetStockTransactionsAsync(int page = 1, int pageSize = 10, string? search = null);
    }
}
