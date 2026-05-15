using InventoryManagement.API.Interfaces;
using InventoryManagement.Shared.Models;
using InventoryManagement.Shared.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InventoryManagement.API.Endpoints
{
    public static class ProductEndpoints
    {
        public static RouteGroupBuilder MapProductEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/", async (IProductService productService, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null) =>
            {
                var result = await productService.GetProductsAsync(page, pageSize, search);
                return Results.Ok(ServiceResponse<PagedResult<ProductListDto>>.SuccessResponse(result));
            });

            group.MapGet("/search-combinations", async (string? search, bool favouritesOnly, IProductService productService) =>
            {
                var result = await productService.SearchProductCombinationsAsync(search, favouritesOnly);
                return Results.Ok(ServiceResponse<List<CombinationDto>>.SuccessResponse(result));
            });

            group.MapGet("/{id:guid}", async (Guid id, IProductService productService) =>
            {
                var product = await productService.GetProductByIdAsync(id);
                return product is not null
                    ? Results.Ok(ServiceResponse<ProductCreateUpdateDto>.SuccessResponse(product))
                    : Results.NotFound(ServiceResponse.FailureResponse("Product not found", statusCode: 404));
            });

            group.MapPost("/save", async (ProductCreateUpdateDto dto, IProductService productService, ClaimsPrincipal user) =>
            {
                try
                {
                    var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
                    var id = await productService.SaveOrUpdateProductAsync(dto, userId);
                    return Results.Ok(ServiceResponse<Guid>.SuccessResponse(id, "Product saved successfully"));
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(ServiceResponse.FailureResponse(ex.Message));
                }
            });

            group.MapPost("/{id:guid}/toggle-favourite", async (Guid id, IProductService productService) =>
            {
                await productService.ToggleFavouriteAsync(id);
                return Results.Ok(ServiceResponse.SuccessResponse());
            });

            group.MapPost("/{id:guid}/toggle-active", async (Guid id, IProductService productService) =>
            {
                await productService.ToggleActiveAsync(id);
                return Results.Ok(ServiceResponse.SuccessResponse());
            });

            group.MapGet("/stock-transactions", async (IProductService productService, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null) =>
            {
                var result = await productService.GetStockTransactionsAsync(page, pageSize, search);
                return Results.Ok(ServiceResponse<PagedResult<StockTransactionDto>>.SuccessResponse(result));
            });

            return group;
        }
    }
}
