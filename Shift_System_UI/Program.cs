using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Shift_System.Application;
using Shift_System.Application.Extensions;
using Shift_System.Infrastructure.Extensions;
using Shift_System.Infrastructure.Services;
using Shift_System.Persistence.Contexts;
using Shift_System.Persistence.Extensions;
using Shift_System_UI.Data;
using static Shift_System_UI.Controllers.UserController;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();

// IHttpContextAccessor ekleyin
builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpClient<GoogleGeocodingService>();

// HttpClient servisini ekleyin
builder.Services.AddHttpClient("ApiClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["TokenOptions:BaseApiUrl"]);  // API'nin temel adresini buraya yazýn
    client.DefaultRequestHeaders.Add("Accept", "application/json");

    // Örneðin, burada Bearer token'ý da ekleyebilirsiniz, ancak token dinamik olarak deðiþeceði için
    // her bir istek öncesinde token'ý eklemek daha doðru olur
});

builder.Services.AddScoped<ApiService>();
builder.Services.AddScoped<WebSiteSettingService>();

// HttpContextAccessor ve Session servisini ekleyin
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(99999); // Oturum süresi, 15 dakika
    options.Cookie.HttpOnly = false; // Sadece HTTP istekleriyle eriþim
    options.Cookie.IsEssential = true; // GDPR uyumluluðu için gerekli
    options.Cookie.SecurePolicy = CookieSecurePolicy.None; // Sadece HTTPS üzerinden gönder
});

// Add services to the container with authentication and authorization settings.
builder.Services.AddControllersWithViews(config =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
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
    options.Cookie.SecurePolicy = CookieSecurePolicy.None; // Geliþtirme için uygun. Yayýn aþamasýnda sadece https istekler için Always yap
    options.ExpireTimeSpan = TimeSpan.FromMinutes(99999);
    options.LoginPath = "/Panel/Account/Login/";
    options.AccessDeniedPath = "/Panel/Auth/AccessDenied/";
    options.SlidingExpiration = true; // Her istekle birlikte süresini uzat
});

var app = builder.Build();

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
app.UseSession(); // Session middleware'i kullanýma alýn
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
