using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Services;

namespace InventoryManagement.API.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IPurchaseService, PurchaseService>();
            services.AddScoped<IInvoiceService, InvoiceService>();
            
            services.AddScoped<ISettingsService, SettingsService>();
            
            // Add other services here as we create them
            
            return services;
        }
    }
}
