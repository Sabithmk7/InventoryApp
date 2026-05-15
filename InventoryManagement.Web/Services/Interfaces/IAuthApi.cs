using InventoryManagement.Shared.Models;
using InventoryManagement.Shared.Models.DTOs;
using Refit;

namespace InventoryManagement.Web.Services.Interfaces
{
    public interface IAuthApi
    {
        [Post("/api/auth/login")]
        Task<ServiceResponse<LoginResponse>> LoginAsync([Body] LoginRequest request);
    }
}
