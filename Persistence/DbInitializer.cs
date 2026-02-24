using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Identity;

namespace Persistence
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(
            DiscountsDbContext context,
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            // Identity Seeding
            await SeedRolesAsync(roleManager);
            await SeedAdminAsync(userManager);

            // Domain Seeding
            var merchant = await SeedMerchantAsync(userManager, context);
            await SeedCustomerAsync(userManager, context);

            // Content Seeding
            await SeedCategoriesAsync(context);
            await SeedOffersAsync(context, merchant);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { nameof(UserRole.Admin), nameof(UserRole.Merchant), nameof(UserRole.Customer) };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        private static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager)
        {
            var adminEmail = "admin@discounts.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true, IsActive = true };
                await userManager.CreateAsync(adminUser, "Admin123!");
                await userManager.AddToRoleAsync(adminUser, nameof(UserRole.Admin));
            }
        }

        private static async Task<Merchant> SeedMerchantAsync(UserManager<ApplicationUser> userManager, DiscountsDbContext context)
        {
            var merchantEmail = "info@burgers.com";
            var merchantUser = await userManager.FindByEmailAsync(merchantEmail);

            if (merchantUser == null)
            {
                merchantUser = new ApplicationUser { UserName = merchantEmail, Email = merchantEmail, EmailConfirmed = true, IsActive = true };
                await userManager.CreateAsync(merchantUser, "Merchant123!");
                await userManager.AddToRoleAsync(merchantUser, nameof(UserRole.Merchant));
            }

            var merchantDomain = await context.Merchants.FirstOrDefaultAsync(m => m.IdentityId == merchantUser.Id);
            if (merchantDomain == null)
            {
                merchantDomain = new Merchant(
                    identityId: merchantUser.Id,
                    companyName: "Delicious Burgers Co.",
                    contactEmail: merchantEmail
                );
                await context.Merchants.AddAsync(merchantDomain);
                await context.SaveChangesAsync();
            }

            return merchantDomain;
        }

        private static async Task SeedCustomerAsync(UserManager<ApplicationUser> userManager, DiscountsDbContext context)
        {
            var customerEmail = "customer@test.com";
            var customerUser = await userManager.FindByEmailAsync(customerEmail);

            if (customerUser == null)
            {
                customerUser = new ApplicationUser { UserName = customerEmail, Email = customerEmail, EmailConfirmed = true, IsActive = true };
                await userManager.CreateAsync(customerUser, "Customer123!");
                await userManager.AddToRoleAsync(customerUser, nameof(UserRole.Customer));
            }

            var customerDomain = await context.Customers.FirstOrDefaultAsync(c => c.IdentityId == customerUser.Id);
            if (customerDomain == null)
            {
                customerDomain = new Customer(
                    identityId: customerUser.Id,
                    firstName: "John",
                    lastName: "Doe"
                );
                await context.Customers.AddAsync(customerDomain);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedCategoriesAsync(DiscountsDbContext context)
        {
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new Category("Food & Dining"),
                    new Category("Entertainment"),
                    new Category("Beauty & Spa"),
                    new Category("Retail")
                };
                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedOffersAsync(DiscountsDbContext context, Merchant merchantDomain)
        {
            if (!await context.Offers.AnyAsync())
            {
                var category = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Food & Dining");

                if (category == null)
                {
                    category = new Category("Food & Dining");
                    await context.Categories.AddAsync(category);
                    await context.SaveChangesAsync();
                }

                var offers = new List<Offer>
                {
                    new Offer(
                        title: "50% Off Premium Coffee",
                        description: "Get the best coffee in town for half price.",
                        originalPrice: 20m,
                        discountedPrice: 10m,
                        stock: 100,
                        start: DateTime.UtcNow,
                        end: DateTime.UtcNow.AddDays(30),
                        merchantId: merchantDomain.MerchantId,
                        categoryId: category.CategoryId,
                        imageFile: "offers/coffee.jpg"
                    ),
                    new Offer(
                        title: "Grand Opening - 40% Off Menu",
                        description: "Celebrate our opening with great discounts.",
                        originalPrice: 100m,
                        discountedPrice: 60m,
                        stock: 100,
                        start: DateTime.UtcNow.AddDays(2),
                        end: DateTime.UtcNow.AddDays(32),
                        merchantId: merchantDomain.MerchantId,
                        categoryId: category.CategoryId,
                        imageFile: "offers/restaurant.jpg"
                    )
                };

                // Approve the first one so it shows up in public queries
                offers[0].Approve();

                await context.Offers.AddRangeAsync(offers);
                await context.SaveChangesAsync();
            }
        }
    }
}