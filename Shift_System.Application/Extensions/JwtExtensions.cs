using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Shift_System.Domain.Entities.Models;
using System.Text;

namespace Shift_System.Application.Extensions
{
    public static class JwtExtensions
    {
        public static void AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            // appsettings.json'daki TokenOptions bölümünü okuma
            var tokenOptions = configuration.GetSection("TokenOptions").Get<TokenOptionsModel>();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true, // Issuer doğrulaması etkin
                    ValidateAudience = true, // Audience doğrulaması etkin
                    ValidAudience = tokenOptions?.Audience,
                    ValidIssuer = tokenOptions?.Issuer,
                    ValidateLifetime = true, // Token süresinin kontrolü etkin
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenOptions?.SecurityKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });

            services.AddControllersWithViews(config =>
            {
                var policy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
                config.Filters.Add(new AuthorizeFilter(policy));
            });
        }
    }
}
