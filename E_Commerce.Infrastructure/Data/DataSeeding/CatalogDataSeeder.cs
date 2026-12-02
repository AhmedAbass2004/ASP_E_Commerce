using System.Text.Json;
using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Enities;
using E_Commerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Infrastructure.Data.DataSeeding
{
    internal class CatalogDataSeeder : IDataSeeder
    {
        private readonly StoreDbContext _dbContext;
        private readonly ILogger<CatalogDataSeeder> _logger;

        public CatalogDataSeeder(StoreDbContext dbContext, ILogger<CatalogDataSeeder> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigrations.Any())
                {
                    _logger.LogInformation($"Adding {pendingMigrations.Count()} migrations...");
                    await _dbContext.Database.MigrateAsync(ct);
                }

                var seedRoot = Path.Combine(AppContext.BaseDirectory, "SeedingData");

                await LoadDataFromFile<ProductBrand, int>(seedRoot, "brands.json", ct);
                await LoadDataFromFile<ProductType, int>(seedRoot, "types.json", ct);
                await LoadDataFromFile<Product, int>(seedRoot, "products.json", ct);

                var result = await _dbContext.SaveChangesAsync(ct);

                if (result > 0)
                    _logger.LogInformation(
                        $"Catalog data is seeded successfully with {result} rows count"
                    );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to seed catalog data");
            }
        }

        private async Task LoadDataFromFile<TEntity, TKey>(
            string FolderPath,
            string fileName,
            CancellationToken ct
        )
            where TEntity : BaseEntity<TKey>
        {
            if (await _dbContext.Set<TEntity>().AnyAsync(ct))
            {
                _logger.LogInformation(
                    $"The table of entity {typeof(TEntity).Name} already has data"
                );
                return;
            }

            var filePath = Path.Combine(FolderPath, fileName);
            if (!File.Exists(filePath))
            {
                _logger.LogWarning($"The File \"{fileName}\" doesn't exist");
                return;
            }

            using var fileStream = File.OpenRead(filePath);

            var options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
            var items = await JsonSerializer.DeserializeAsync<IEnumerable<TEntity>>(
                fileStream,
                options
            );

            if (items?.Any() ?? false)
                _dbContext.AddRange(items);
        }
    }
}
