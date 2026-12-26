using E_Commerce.Application.Contracts;
using E_Commerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            services.AddAutoMapper(c => { } , typeof(ApplicationServiceRegistration).Assembly);
            services.AddScoped<IProductService , ProductService>();
            services.AddScoped<IBasketService , BasketService>();
            services.AddSingleton<ICacheService , CacheService>();
            services.AddScoped<IAuthenticationService , AuthenticationService>();
            services.AddScoped<IOrderService , OrderService>();
            services.AddScoped<IPaymentService , PaymentService>();

            return services;
        }
    }
}
