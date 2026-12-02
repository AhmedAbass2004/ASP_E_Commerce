using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Infrastructure.Identity.DataSeeding
{
    internal class IdentityDataSeeder : IDataSeeder
    {
        private readonly StoreIdentityDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<IdentityDataSeeder> _logger;

        public IdentityDataSeeder(
            StoreIdentityDbContext dbContext,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<IdentityDataSeeder> logger
        )
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigrations.Any())
                {
                    _logger.LogInformation("Applying pending migrations for IdentityDbContext...");
                    await _dbContext.Database.MigrateAsync(ct);
                }

                if (!await _roleManager.Roles.AnyAsync(ct))
                {
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                if (!await _userManager.Users.AnyAsync(ct))
                {
                    var superAdminUser = new ApplicationUser
                    {
                        UserName = "AhmedAbass",
                        Email = "ahmed@gmail.com",
                        DisplayName = "Ahmed Abass",
                        PhoneNumber = "01234567890",
                    };
                    var createResult = await _userManager.CreateAsync(superAdminUser, "Ahmed@123");
                    if (createResult.Succeeded)
                        await _userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");
                    else
                    {
                        var errors = string.Join(
                            ", ",
                            createResult.Errors.Select(e => e.Description)
                        );
                        _logger.LogError("Failed to create SuperAdmin user: {Errors}", errors);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while seeding identity data.");
            }
        }
    }
}
