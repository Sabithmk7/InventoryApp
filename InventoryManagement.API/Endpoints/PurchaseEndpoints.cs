using InventoryManagement.API.Interfaces;
using InventoryManagement.Shared.Models;
using InventoryManagement.Shared.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InventoryManagement.API.Endpoints
{
    public static class PurchaseEndpoints
    {
        public static RouteGroupBuilder MapPurchaseEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/", async (IPurchaseService purchaseService, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null) =>
            {
                var result = await purchaseService.GetPurchasesAsync(page, pageSize, search);
                return Results.Ok(ServiceResponse<PagedResult<PurchaseListDto>>.SuccessResponse(result));
            });

            group.MapGet("/{id:guid}", async (Guid id, IPurchaseService purchaseService) =>
            {
                var purchase = await purchaseService.GetPurchaseByIdAsync(id);
                return purchase is not null 
                    ? Results.Ok(ServiceResponse<PurchaseDto>.SuccessResponse(purchase)) 
                    : Results.NotFound(ServiceResponse.FailureResponse("Purchase not found", statusCode: 404));
            });

            group.MapPost("/save", async (PurchaseDto dto, IPurchaseService purchaseService, ClaimsPrincipal user) =>
            {
                try
                {
                    var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
                    if (string.IsNullOrEmpty(userIdClaim)) return Results.Unauthorized();
                    
                    var userId = Guid.Parse(userIdClaim);
                    var id = await purchaseService.SaveOrUpdatePurchaseAsync(dto, userId);
                    return Results.Ok(ServiceResponse<Guid>.SuccessResponse(id, "Purchase saved successfully"));
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(ServiceResponse.FailureResponse(ex.Message));
                }
            });

            group.MapDelete("/{id:guid}", async (Guid id, IPurchaseService purchaseService) =>
            {
                try
                {
                    await purchaseService.DeletePurchaseAsync(id);
                    return Results.Ok(ServiceResponse.SuccessResponse("Purchase deleted successfully"));
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(ServiceResponse.FailureResponse(ex.Message));
                }
            });

            return group;
        }
    }
}
