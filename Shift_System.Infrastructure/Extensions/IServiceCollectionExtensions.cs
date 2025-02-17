using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Shift_System.Application.Features.Payments;
using Shift_System.Application.Interfaces;
using Shift_System.Domain.Common;
using Shift_System.Domain.Common.Interfaces;
using Shift_System.Shared.Helpers;

namespace Shift_System.Infrastructure.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static void AddInfrastructureLayer(this IServiceCollection services)
        {
            services.AddServices();
        }
        private static void AddServices(this IServiceCollection services)
        {
            services
                .AddTransient<IMediator, Mediator>()
                .AddTransient<IDomainEventDispatcher, DomainEventDispatcher>()
                .AddTransient<IDateTimeService, DateTimeService>()
                .AddTransient<IEmailService, EmailService>()
                .AddScoped<ISmsService, SmsService>()
                .AddScoped<IRoleAssignmentService, RoleAssignmentService>()
                .AddScoped<IUserEditRoleService, UserEditRoleService>()
                .AddScoped<IUserManagementService, UserManagementService>()
                .AddScoped<IUserRoleService, UserRoleService>()
                .AddScoped<IUserCreateService, UserCreateService>()
                .AddScoped<IUserLogSaveService, UserLogSaveService>()
                .AddScoped<IBannerService, BannerService>()
                .AddScoped<ISliderService, SliderService>()
               .AddScoped<IPaymentCardService, PaymentCardService>()
               .AddScoped<IOrderService, OrderService>()
               .AddScoped<INotificationService, NotificationService>()
               .AddScoped<IProductService, ProductService>()
               .AddScoped<ITicketService, TicketService>()
               .AddScoped<IBrandService, BrandService>()
            .AddSingleton<EncryptionHelper>();
            ////////////////////////////////////////////////////////////////////////////////
        }
    }
}