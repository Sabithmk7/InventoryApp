using Microsoft.JSInterop;

namespace InventoryManagement.Web.Services
{
    public interface ILocalStorageService
    {
        Task SetItemAsync<T>(string key, T value);
        Task<T?> GetItemAsync<T>(string key);
        Task RemoveItemAsync(string key);
    }

    public class LocalStorageService : ILocalStorageService
    {
        private readonly IJSRuntime _jsRuntime;

        public LocalStorageService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task SetItemAsync<T>(string key, T value)
        {
            var valueToStore = typeof(T) == typeof(string) 
                ? value?.ToString() 
                : System.Text.Json.JsonSerializer.Serialize(value);
            
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", key, valueToStore);
        }

        public async Task<T?> GetItemAsync<T>(string key)
        {
            var value = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", key);
            if (string.IsNullOrEmpty(value)) return default;

            if (typeof(T) == typeof(string))
            {
                return (T)(object)value;
            }

            return System.Text.Json.JsonSerializer.Deserialize<T>(value);
        }

        public async Task RemoveItemAsync(string key)
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", key);
        }
    }
}
