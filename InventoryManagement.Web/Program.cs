using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Authorization;
using InventoryManagement.Web;
using InventoryManagement.Web.Services;
using InventoryManagement.Web.Providers;
using InventoryManagement.Web.Handlers;
using InventoryManagement.Web.Services.Interfaces;
using MudBlazor.Services;
using Refit;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// MudBlazor
builder.Services.AddMudServices();

// Services
builder.Services.AddScoped<ILocalStorageService, LocalStorageService>();

// Auth
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<CustomAuthStateProvider>());

// Http Handlers & Refit Clients
builder.Services.AddTransient<AuthHeaderHandler>();

void ConfigureRefit(IHttpClientBuilder clientBuilder)
{
    clientBuilder
        .ConfigureHttpClient(c => c.BaseAddress = new Uri("http://localhost:5225/"))
        .AddHttpMessageHandler<AuthHeaderHandler>();
}

ConfigureRefit(builder.Services.AddRefitClient<IAuthApi>());
ConfigureRefit(builder.Services.AddRefitClient<IProductApi>());
ConfigureRefit(builder.Services.AddRefitClient<IPurchaseApi>());
ConfigureRefit(builder.Services.AddRefitClient<ISalesApi>());
ConfigureRefit(builder.Services.AddRefitClient<ISettingsApi>());

// Fallback HttpClient for standard calls if needed
builder.Services.AddHttpClient("InventoryAPI", client => client.BaseAddress = new Uri("http://localhost:5225/"))
    .AddHttpMessageHandler<AuthHeaderHandler>();
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("InventoryAPI"));

await builder.Build().RunAsync();
