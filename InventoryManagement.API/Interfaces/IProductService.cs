using InventoryManagement.Shared.Models.DTOs;

namespace InventoryManagement.API.Interfaces
{
    public interface IProductService
    {
        Task<PagedResult<ProductListDto>> GetProductsAsync(int page, int pageSize, string? search);
        Task<ProductCreateUpdateDto?> GetProductByIdAsync(Guid id);
        Task<Guid> SaveOrUpdateProductAsync(ProductCreateUpdateDto dto, Guid userId);
        Task<List<CombinationDto>> SearchProductCombinationsAsync(string? search, bool favouritesOnly = false);
        Task ToggleFavouriteAsync(Guid id);
        Task ToggleActiveAsync(Guid id);
        Task<PagedResult<StockTransactionDto>> GetStockTransactionsAsync(int page, int pageSize, string? search);
    }
}
