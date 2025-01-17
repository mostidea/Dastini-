using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace Shift_System.Infrastructure.Services
{
    public class ApiKeyAttribute : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var headers = context.HttpContext.Request.Headers;

            // Dependency Injection ile StoreKeyService'i al
            var storeKeyService = context.HttpContext.RequestServices.GetRequiredService<StoreKeyService>();

            // Header'lardan değerleri al
            if (!headers.TryGetValue("x-store-id", out var storeIdHeader) ||
                !headers.TryGetValue("x-api-key", out var apiKeyHeader))
            {
                context.Result = new UnauthorizedObjectResult(new { message = "StoreId veya ApiKey eksik." });
                return;
            }

            if (!Guid.TryParse(storeIdHeader, out var storeId))
            {
                context.Result = new BadRequestObjectResult(new { message = "Geçersiz StoreId formatı." });
                return;
            }

            // Doğrulama
            var result = await storeKeyService.ValidateStoreAsync(storeId, apiKeyHeader);

            if (!result.Success)
            {
                context.Result = new UnauthorizedObjectResult(new { message = result.Message });
                return;
            }

            await next(); // Doğrulama başarılı, işleme devam
        }
    }
}
