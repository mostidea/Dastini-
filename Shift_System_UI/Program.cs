using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Shift_System.Application;
using Shift_System.Application.Extensions;
using Shift_System.Infrastructure.Extensions;
using Shift_System.Infrastructure.Services;
using Shift_System.Persistence.Extensions;

var builder = WebApplication.CreateBuilder(args);

FirebaseApp.Create(new AppOptions()
{
    Credential = GoogleCredential.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dastini-7db4b-firebase-adminsdk-4t72b-df496ffc53.json")),
});

builder.Services.AddSignalR();
// Kullanýcý ID'lerini SignalR için baðlama saðlayýcý
//builder.Services.AddSingleton<IUserIdProvider, NameUserIdProvider>();

// IHttpContextAccessor ekleyin
builder.Services.AddHttpContextAccessor();

// HttpClient servisini ekleyin
builder.Services.AddHttpClient("ApiClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["TokenOptions:BaseApiUrl"]); // API'nin temel adresini buraya yazýn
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
    options.LoginPath = "/Account/Login/";
    options.AccessDeniedPath = "/Auth/AccessDenied/";
    options.SlidingExpiration = true; // Her istekle birlikte süresini uzat
});

var app = builder.Build();

app.MapHub<NotificationHub>("/notificationHub");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await RoleAndUserInitialization.InitializeRolesAndSuperAdminAsync(services, builder.Configuration);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Auth/Page404/", "?code={0}");
app.UseSession(); // Session middleware'i kullanýma alýn
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication(); // Ensure authentication middleware is in the correct order
app.UseAuthorization(); // Authorization middleware should come after authentication

app.MapDefaultControllerRoute();

app.Run();
