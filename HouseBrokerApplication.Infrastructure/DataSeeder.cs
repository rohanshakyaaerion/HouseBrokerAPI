using HouseBrokerApplication.Domain.Entities;
using HouseBrokerApplication.Domain.Enums;
using HouseBrokerApplication.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace HouseBrokerApplication.Infrastructure
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<AppDbContext>();
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("HouseBrokerApplication.Infrastructure.DataSeeder");

            try
            {
                await context.Database.MigrateAsync();

                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

                // seed roles
                var roles = Enum.GetValues<RoleEnum>().Select(x => new IdentityRole()
                {
                    Name = x.ToString()
                });
                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role.Name))
                    {
                        await roleManager.CreateAsync(
                            new IdentityRole(role.Name));
                    }
                }

                async Task EnsureUser(string email, string password, string role)
                {
                    var existing = await userManager.FindByEmailAsync(email);
                    if (existing == null)
                    {
                        var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
                        var createResult = await userManager.CreateAsync(user, password);
                        if (createResult.Succeeded)
                        {
                            var result = await userManager.AddToRoleAsync(user, role);
                        }
                        else
                        {
                            logger.LogWarning("Failed to create user {Email}: {Errors}", email, string.Join(",", createResult.Errors.Select(e => e.Description)));
                        }
                    }
                }

                await EnsureUser("broker1@example.com", "P@ssword1", RoleEnum.Broker.ToString());
                await EnsureUser("broker2@example.com", "P@ssword1", RoleEnum.Broker.ToString());
                await EnsureUser("seeker1@example.com", "P@ssword1", RoleEnum.Seeker.ToString());
                await EnsureUser("seeker2@example.com", "P@ssword1", RoleEnum.Seeker.ToString());

                await SeedCommissionSettingsAsync(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while migrating or seeding the database.");
                throw;
            }
        }

        private static async Task SeedCommissionSettingsAsync(AppDbContext context)
        {
            if (!await context.CommissionSettings.AnyAsync())
            {
                var commissionSettings = new List<CommissionSetting>
                {
                    // Price < 50,00,000 -> 2%
                    new CommissionSetting
                    {
                        Id = Guid.NewGuid(),
                        MinPrice = 0,
                        MaxPrice = 5000000,
                        Percentage = 2.0m
                    },
                    // Price between 50,00,000 and 1 crore -> 1.75%
                    new CommissionSetting
                    {
                        Id = Guid.NewGuid(),
                        MinPrice = 5000001,
                        MaxPrice = 10000000,
                        Percentage = 1.75m
                    },
                    // Price >= 1 crore -> 1.5%
                    new CommissionSetting
                    {
                        Id = Guid.NewGuid(),
                        MinPrice = 10000001,
                        MaxPrice = null,
                        Percentage = 1.5m
                    }
                };

                context.CommissionSettings.AddRange(commissionSettings);
                await context.SaveChangesAsync();
            }
        }
    }
}
