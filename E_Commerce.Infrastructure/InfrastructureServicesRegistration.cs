using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data;
using E_Commerce.Infrastructure.DataSeeding;
using E_Commerce.Infrastructure.Identity.Data;
using E_Commerce.Infrastructure.Identity.Entities;
using E_Commerce.Infrastructure.Identity.Service;
using E_Commerce.Infrastructure.Payments;
using E_Commerce.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;

namespace E_Commerce.Infrastructure
{
    public static class InfrastructureServicesRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services , IConfiguration configuration)
        {
            services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddDbContext<StoreIdentityDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("IdentityConnection"));
            });

            services.AddKeyedScoped<IDataSeeder , CatalogDataSeeder>("Catalog");
            services.AddKeyedScoped<IDataSeeder , IdentityDataSeeder>("Identity");
            services.AddScoped<IUnitOfWork , UnitOfWork>();
            services.AddScoped<IBasketRepository , BasketRepository>();
            services.AddSingleton<IConnectionMultiplexer>(config =>
            {
                return ConnectionMultiplexer.Connect(configuration.GetConnectionString("RadisConnection")!);
            });

            services.AddSingleton<ICacheRepository , CacheRepository>();

            services.AddIdentityCore<ApplicationUser>()
                    .AddRoles<IdentityRole>()
                    .AddEntityFrameworkStores<StoreIdentityDbContext>();

            services.AddScoped<IIdentityService , IdentityService>();
            services.AddScoped<ITokenService , TokenService>();
            services.AddSingleton<IPaymentGateway , StripePaymentGateway>();

            var jwtSettind = configuration.GetSection("JWT").Get<JwtSettings>()
                                         ?? throw new InvalidOperationException("JWT Setting Is Missing");

            services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(opt =>
            {
                opt.SaveToken = true;
                opt.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true ,
                    ValidIssuer = jwtSettind.Issuer ,
                    ValidateAudience = true ,
                    ValidAudience = jwtSettind.Audience ,
                    ValidateLifetime = true ,
                    RequireExpirationTime = true ,
                    ValidateIssuerSigningKey = true ,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettind.SecretKey)) ,
                    ClockSkew = TimeSpan.Zero
                };
            });

            return services;
        }
    }
}
