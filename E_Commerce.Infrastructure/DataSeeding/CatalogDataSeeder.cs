using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Products;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace E_Commerce.Infrastructure.DataSeeding
{
    internal class CatalogDataSeeder : IDataSeeder
    {
        private readonly StoreDbContext _context;
        private readonly ILogger _logger;

        public CatalogDataSeeder(StoreDbContext context , ILogger<CatalogDataSeeder> logger)
        {
            _context = context;
            _logger = logger;
        }


        public async Task SeedDataAsync(CancellationToken ct)
        {
            try
            {
                var pendingMigration = await _context.Database.GetPendingMigrationsAsync(ct);
                if ( pendingMigration.Any() )
                    await _context.Database.MigrateAsync(ct);

                var seedRoot = Path.Combine(AppContext.BaseDirectory , "DataSeed");

                await SeedIfEmptyAsync<ProductType , int>(seedRoot , "types.json" , ct);
                await SeedIfEmptyAsync<ProductBrand , int>(seedRoot , "brands.json" , ct);
                await SeedIfEmptyAsync<Product , int>(seedRoot , "products.json" , ct);
                await SeedIfEmptyAsync<DeliveryMethod , int>(seedRoot , "delivery.json" , ct);

                var Result = await _context.SaveChangesAsync();
                if ( Result > 0 )
                    _logger.LogInformation($"{Result} Rows Seeded Successfully");
                else
                    _logger.LogInformation("Database Already Seeded");

            }
            catch ( Exception ex )
            {
                _logger.LogError(ex , "An Error Occurred While Data Seeding");
            }
        }
        private async Task SeedIfEmptyAsync<T, TKey>(string rootPath , string fileName , CancellationToken ct = default) where T : BaseEntity<TKey>
        {
            if ( await _context.Set<T>().AnyAsync(ct) )
            {
                _logger.LogInformation("Table Already Has Data");
                return;
            }

            var filePath = Path.Combine(rootPath , fileName);
            if ( !File.Exists(filePath) )
            {
                _logger.LogWarning($"{filePath} Not Exist");
                return;
            }

            await using var fileStream = File.OpenRead(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true ,
            };

            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream , options , ct);
            if ( items?.Any() ?? false )
                _context.Set<T>().AddRange(items);
        }

    }
}

