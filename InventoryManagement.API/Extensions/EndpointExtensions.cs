using InventoryManagement.API.Endpoints;

namespace Microsoft.AspNetCore.Builder
{
    public static class EndpointExtensions
    {
        public static WebApplication MapEndpoints(this WebApplication app)
        {
            var apiGroup = app.MapGroup("/api");

            // Auth Group
            apiGroup.MapGroup("/auth").MapAccountGroupEndpoints();

            // Products Group
            apiGroup.MapGroup("/products").MapProductEndpoints().RequireAuthorization();

            // Purchase Group
            apiGroup.MapGroup("/purchases").MapPurchaseEndpoints().RequireAuthorization();

            // Sales Group
            apiGroup.MapGroup("/sales").MapInvoiceEndpoints().RequireAuthorization();

            // Settings Group
            apiGroup.MapGroup("/settings").MapSettingsEndpoints().RequireAuthorization();

            return app;
        }
    }
}
