using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.OpenApi.Models;
using Shift_System.Application;
using Shift_System.Application.Extensions;
using Shift_System.Application.Interfaces;
using Shift_System.Infrastructure.Services;
using Shift_System.Persistence.Extensions;
using Shift_System.WebAPI.Controllers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<PapelSettings>(builder.Configuration.GetSection("PapelSettings"));
builder.Services.AddScoped<PapelCallbackValidator>();

FirebaseApp.Create(new AppOptions()
{
    Credential = GoogleCredential.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dastini-7db4b-firebase-adminsdk-4t72b-df496ffc53.json")),
});

builder.Services.AddSignalR();

builder.Services.AddHttpClient<PaymentService>();

// CORS yapýlandýrmasý
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", builder =>
    {
        //builder.WithOrigins("http://localhost:7280", "https://localhost:7280") // Web uygulamanýzýn URL'sini buraya yazýn
        builder.WithOrigins("http://104.247.163.183:7081", "https://104.247.163.183:7081") // Web uygulamanýzýn URL'sini buraya yazýn
               .AllowAnyHeader()
               .AllowAnyMethod()
               .AllowCredentials(); // Kimlik bilgileri gönderimine izin ver
    });
});

builder.Services.AddTransient<IAuthService, AuthService>();

// Uygulama servislerini ekleyin
builder.Services.AddApplicationLayer();
builder.Services.AddInfrastructureLayer();
builder.Services.AddPersistenceLayer(builder.Configuration);

// Swagger için Bearer Token Yapýlandýrmasý
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "DastiniApiProject", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\""
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

builder.Services.AddJwtAuthentication(builder.Configuration);

var app = builder.Build();

app.MapHub<NotificationHub>("/notificationHub");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await RoleAndUserInitialization.InitializeRolesAndSuperAdminAsync(services, builder.Configuration);
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    });
}

// Middleware sýralamasý
app.UseCors("AllowSpecificOrigins");

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
