using InventoryManagement.Shared.Models.DTOs;
using InventoryManagement.Web.Providers;
using InventoryManagement.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MudBlazor;
using Refit;
using InventoryManagement.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using InventoryManagement.Shared.Models;

namespace InventoryManagement.Web.Pages
{
    [AllowAnonymous]
    public partial class Login
    {
        [Inject] private IAuthApi AuthApi { get; set; } = default!;
        [Inject] private ILocalStorageService LocalStorage { get; set; } = default!;
        [Inject] private AuthenticationStateProvider AuthStateProvider { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;
        [Inject] private ISnackbar Snackbar { get; set; } = default!;

        private LoginRequest loginRequest = new();
        private bool success;
        private bool loading;
        private MudForm form = default!;

        private bool _passwordVisibility;
        private InputType _passwordInput = InputType.Password;
        private string _passwordInputIcon = Icons.Material.Filled.VisibilityOff;

        private void TogglePasswordVisibility()
        {
            if (_passwordVisibility)
            {
                _passwordVisibility = false;
                _passwordInputIcon = Icons.Material.Filled.VisibilityOff;
                _passwordInput = InputType.Password;
            }
            else
            {
                _passwordVisibility = true;
                _passwordInputIcon = Icons.Material.Filled.Visibility;
                _passwordInput = InputType.Text;
            }
        }

        private async Task HandleLogin()
        {
            loading = true;
            try
            {
                var response = await AuthApi.LoginAsync(loginRequest);

                if (response.Success && response.Data != null)
                {
                    await LocalStorage.SetItemAsync("authToken", response.Data.Token);
                    ((CustomAuthStateProvider)AuthStateProvider).NotifyUserAuthentication(response.Data.Token);
                    Snackbar.Add(response.Message ?? "Login successful!", Severity.Success);
                    Navigation.NavigateTo("/");
                }
            }
            catch (Exception ex)
            {
                HandleError(ex, "Login");
            }
            finally
            {
                loading = false;
            }
        }

        private void HandleError(Exception ex, string action)
        {
            if (ex is ApiException apiEx)
            {
                try
                {
                    var apiResponse = System.Text.Json.JsonSerializer.Deserialize<ServiceResponse<object>>(apiEx.Content!, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (apiResponse != null && !string.IsNullOrEmpty(apiResponse.Message))
                    {
                        Snackbar.Add(apiResponse.Message, Severity.Error);
                        return;
                    }
                }
                catch { }
                Snackbar.Add(apiEx.Content ?? "Login failed", Severity.Error);
            }
            else
            {
                Snackbar.Add($"An error occurred during {action}: {ex.Message}", Severity.Error);
            }
        }
    }
}
