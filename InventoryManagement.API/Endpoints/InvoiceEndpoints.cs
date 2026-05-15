using InventoryManagement.API.Interfaces;
using InventoryManagement.Shared.Models;
using InventoryManagement.Shared.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InventoryManagement.API.Endpoints
{
    public static class InvoiceEndpoints
    {
        public static RouteGroupBuilder MapInvoiceEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/", async (IInvoiceService invoiceService, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null) =>
            {
                var result = await invoiceService.GetInvoicesAsync(page, pageSize, search);
                return Results.Ok(ServiceResponse<PagedResult<InvoiceListDto>>.SuccessResponse(result));
            });

            group.MapGet("/{id:guid}", async (Guid id, IInvoiceService invoiceService) =>
            {
                var invoice = await invoiceService.GetInvoiceByIdAsync(id);
                return invoice is not null 
                    ? Results.Ok(ServiceResponse<InvoiceDto>.SuccessResponse(invoice)) 
                    : Results.NotFound(ServiceResponse.FailureResponse("Invoice not found", statusCode: 404));
            });

            group.MapPost("/save", async (InvoiceDto dto, IInvoiceService invoiceService, ClaimsPrincipal user) =>
            {
                try
                {
                    var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
                    if (string.IsNullOrEmpty(userIdClaim)) return Results.Unauthorized();
                    
                    var userId = Guid.Parse(userIdClaim);
                    var id = await invoiceService.SaveOrUpdateInvoiceAsync(dto, userId);
                    return Results.Ok(ServiceResponse<Guid>.SuccessResponse(id, "Invoice saved successfully"));
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(ServiceResponse.FailureResponse(ex.Message));
                }
            });

            group.MapDelete("/{id:guid}", async (Guid id, IInvoiceService invoiceService) =>
            {
                try
                {
                    await invoiceService.DeleteInvoiceAsync(id);
                    return Results.Ok(ServiceResponse.SuccessResponse("Invoice deleted successfully"));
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
