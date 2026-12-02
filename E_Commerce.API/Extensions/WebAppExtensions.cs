using E_Commerce.Domain.Contracts;

namespace E_Commerce.API.Extensions
{
    public static class WebAppExtensions
    {
        public static async Task<WebApplication> SeedDataAndApplyMigrationsAsync(
            this WebApplication app
        )
        {
            using var scope = app.Services.CreateScope();

            var seeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>(
                "CatalogDataSeeder"
            );
            await seeder.SeedDataAsync();

            var identitySeeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>(
                "IdentityDataSeeder"
            );
            await identitySeeder.SeedDataAsync();

            return app;
        }
    }
}
