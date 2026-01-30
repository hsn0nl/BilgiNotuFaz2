using Microsoft.EntityFrameworkCore;
using KurumsalBilgiNotu.Server.Models; // Context burada
using KurumsalBilgiNotu.Shared.Models;
using System.Text.Json.Serialization; // <--- BU ÇOK ÖNEMLÝ
using KurumsalBilgiNotu.Server.Services;

System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
var builder = WebApplication.CreateBuilder(args);

// 1. Veritabaný Baðlantýsý (Þifreni kontrol etmeyi unutma)
builder.Services.AddDbContext<BilgiNotuDBContext_aip6>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. JSON Döngü Ayarý (KRÝTÝK KISIM)
// Hem Controllers hem de ControllersWithViews için ayarý ekliyoruz.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

builder.Services.AddRazorPages();

// 3. Servis Kayýtlarý
builder.Services.AddScoped<PersonelService>();

builder.Services.AddScoped<BaslikService>();

builder.Services.AddScoped<YetkiService>();

builder.Services.AddScoped<BilgiNotuService>();

builder.Services.AddScoped<SablonService>();

builder.Services.AddScoped<ArsivService>();

var app = builder.Build();

// Hata ayýklama modundaysak detaylý hata göster
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseDeveloperExceptionPage(); // Bu satýr hatayý tarayýcýda görmemizi saðlar
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();
app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();