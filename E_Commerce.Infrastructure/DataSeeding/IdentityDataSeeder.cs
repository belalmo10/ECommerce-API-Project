using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Identity.Data;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Infrastructure.DataSeeding
{
    internal class IdentityDataSeeder : IDataSeeder
    {
        private readonly StoreIdentityDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<StoreIdentityDbContext> _logger;

        public IdentityDataSeeder(StoreIdentityDbContext dbContext ,
                                  UserManager<ApplicationUser> userManager ,
                                  RoleManager<IdentityRole> roleManager ,
                                  ILogger<StoreIdentityDbContext> logger)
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
                var pendingMigration = await _dbContext.Database.GetPendingMigrationsAsync(ct);
                if ( pendingMigration.Any() )
                    await _dbContext.Database.MigrateAsync(ct);

                if ( !await _roleManager.Roles.AnyAsync(ct) )
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }

                if ( !await _userManager.Users.AnyAsync(ct) )
                {
                    var superAdmin = new ApplicationUser()
                    {
                        DisplayName = "Belal Mohamed" ,
                        Email = "belal@gmail.com" ,
                        UserName = "BelalMo" ,
                        PhoneNumber = "01010688296"
                    };

                    var createResult = await _userManager.CreateAsync(superAdmin , "P@ssw0rd");
                    if ( createResult.Succeeded )
                    {
                        await _userManager.AddToRoleAsync(superAdmin , "SuperAdmin");
                    }
                    else
                    {
                        var Errors = string.Join(';' , createResult.Errors.Select(e => e.Description));
                        _logger.LogWarning($"Can Not Seed Default Admin {Errors}");
                    }
                }
            }
            catch ( Exception ex )
            {
                _logger.LogError(ex , "Identity Data Seeding Failed");
                return;
            }
        }
    }
}
