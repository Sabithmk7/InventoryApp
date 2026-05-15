using InventoryManagement.API.Interfaces;
using InventoryManagement.Shared.Models;
using InventoryManagement.Shared.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Endpoints
{
    public static class AuthEndpoints
    {
        public static RouteGroupBuilder MapAccountGroupEndpoints(this RouteGroupBuilder group)
        {
            group.MapPost("/login", async ([FromBody] LoginRequest request, IAuthService authService) =>
            {
                var result = await authService.LoginAsync(request);
                
                if (result == null)
                {
                    return Results.Json(ServiceResponse.FailureResponse("Invalid username or password", statusCode: 401), statusCode: 401);
                }
                
                return Results.Ok(ServiceResponse<LoginResponse>.SuccessResponse(result, "Login successful"));
            }).AllowAnonymous(); // Allow anonymous login

            return group;
        }
    }
}
