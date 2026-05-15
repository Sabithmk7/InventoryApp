using InventoryManagement.Web.Providers;
using InventoryManagement.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace InventoryManagement.Web.Layout
{
    public partial class LoginDisplay
    {
        [Inject] private NavigationManager Navigation { get; set; } = default!;
        [Inject] private ILocalStorageService LocalStorage { get; set; } = default!;
        [Inject] private AuthenticationStateProvider AuthStateProvider { get; set; } = default!;

        private async Task Logout()
        {
            await LocalStorage.RemoveItemAsync("authToken");
            ((CustomAuthStateProvider)AuthStateProvider).NotifyUserLogout();
            Navigation.NavigateTo("/login");
        }

        private void Login()
        {
            Navigation.NavigateTo("/login");
        }
    }
}
