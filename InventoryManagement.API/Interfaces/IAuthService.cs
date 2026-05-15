using InventoryManagement.Shared.Models.DTOs;

namespace InventoryManagement.API.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
    }
}
