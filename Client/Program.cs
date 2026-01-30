using KurumsalBilgiNotu.Client;
using KurumsalBilgiNotu.Client.Services;
using KurumsalBilgiNotu.Client.Shared;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Radzen;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<UserStateService>();

builder.Services.AddRadzenComponents();

builder.Services.AddScoped<PersonelClientService>();

builder.Services.AddScoped<BaslikClientService>();

builder.Services.AddScoped<YetkiClientService>();

builder.Services.AddScoped<BilgiNotuClientService>();

builder.Services.AddScoped<SablonClientService>();

builder.Services.AddScoped<ArsivClientService>();

// Radzen Servisleri (Bunlarýn hepsi ekli olmalý)
builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<TooltipService>();
builder.Services.AddScoped<ContextMenuService>();

await builder.Build().RunAsync();
