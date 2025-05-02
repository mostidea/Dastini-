using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Extensions.Options;
using Shift_System.Application;
using Shift_System.Application.Extensions;
using Shift_System.Application.Interfaces;
using Shift_System.Infrastructure.Services;
using Shift_System.Persistence.Contexts;
using Shift_System.Persistence.Extensions;
using Shift_System_UI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient<IPaymentService, PaymentService>();

// 🔹 Localization için servisleri ekle
var supportedCultures = new[]
{
  new CultureInfo("en-US"),
  new CultureInfo("tr-TR"),
  new CultureInfo("de-DE")
};

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("tr-TR");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    options.ApplyCurrentCultureToResponseHeaders = true;
});

// 🔹 View'ler için Localization ayarla
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.AddControllersWithViews().AddViewLocalization().AddDataAnnotationsLocalization();

builder.Services.AddSignalR();

// IHttpContextAccessor ekleyin
builder.Services.AddHttpContextAccessor();

// HttpClient servisini ekleyin
builder.Services.AddHttpClient("ApiClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["TokenOptions:BaseApiUrl"]);  // API'nin temel adresini buraya yazın
    client.DefaultRequestHeaders.Add("Accept", "application/json");

    // Örneğin, burada Bearer token'ı da ekleyebilirsiniz, ancak token dinamik olarak değişeceği için
    // her bir istek öncesinde token'ı eklemek daha doğru olur
});

builder.Services.AddScoped<ApiService>();
builder.Services.AddScoped<WebSiteSettingService>();

// HttpContextAccessor ve Session servisini ekleyin
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(2); // Oturum süresi, 15 dakika
    options.Cookie.HttpOnly = false; // Sadece HTTP istekleriyle erişim
    options.Cookie.IsEssential = true; // GDPR uyumluluğu için gerekli
    options.Cookie.SecurePolicy = CookieSecurePolicy.None; // Sadece HTTPS üzerinden gönder
});

// Add services to the container with authentication and authorization settings.
builder.Services.AddControllersWithViews(config =>
{
    var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    config.Filters.Add(new AuthorizeFilter(policy));
});

// Custom service layer extensions
builder.Services.AddApplicationLayer();
builder.Services.AddInfrastructureLayer();
builder.Services.AddPersistenceLayer(builder.Configuration);

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.HttpOnly = false;
    options.Cookie.SecurePolicy = CookieSecurePolicy.None; // Geliştirme için uygun. Yayın aşamasında sadece https istekler için Always yap
    options.ExpireTimeSpan = TimeSpan.FromMinutes(99999);
    options.LoginPath = "/Panel/Account/Login/";
    options.AccessDeniedPath = "/Panel/Auth/AccessDenied/";
    options.SlidingExpiration = true; // Her istekle birlikte süresini uzat
});

// Şifre değiştirme token geçerlilik süresi:
builder.Services.Configure<DataProtectionTokenProviderOptions>(opts =>
{
    opts.TokenLifespan = TimeSpan.FromMinutes(15); // 3 saatlik geçerlilik süresi (istediğin süreyi verebilirsin)
});

var app = builder.Build();

// 🔹 Localization Middleware EKLE! (Dil değişiminin çalışması için GEREKLİ!)
var localizationOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value;
app.UseRequestLocalization(localizationOptions);

app.MapHub<NotificationHub>("/notificationHub");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var dbContext = services.GetRequiredService<ApplicationDbContext>();
    await RoleAndUserInitialization.InitializeRolesAndSuperAdminAsync(services, builder.Configuration);
    await SeedData.SeedDatabaseAsync(dbContext);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Panel/Auth/Page404/", "?code={0}");
app.UseSession(); // Session middleware'i kullanıma alın
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication(); // Ensure authentication middleware is in the correct order
app.UseAuthorization(); // Authorization middleware should come after authentication

//app.MapDefaultControllerRoute();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
      name: "areas",
      pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

    endpoints.MapControllerRoute(
      name: "default",
      pattern: "{controller=Home}/{action=Index}/{id?}");
});

app.Run();
