using InventoryManagement.API.Interfaces;
using InventoryManagement.Shared.Models;
using InventoryManagement.Shared.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Endpoints
{
    public static class SettingsEndpoints
    {
        public static RouteGroupBuilder MapSettingsEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/numbering", async (ISettingsService settingsService) =>
            {
                var result = await settingsService.GetNumberingSetupsAsync();
                return Results.Ok(ServiceResponse<List<NumberingSetupDto>>.SuccessResponse(result));
            });

            group.MapPost("/numbering", async (NumberingSetupDto dto, ISettingsService settingsService) =>
            {
                await settingsService.SaveNumberingSetupAsync(dto);
                return Results.Ok(ServiceResponse.SuccessResponse("Numbering setup saved successfully"));
            });

            return group;
        }
    }
}
