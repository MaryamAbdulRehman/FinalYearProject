using Microsoft.AspNetCore.Identity;
using FYPProject.Models;
using System.Security.Claims;

namespace FYPProject.Services
{
    public class AdminSeederService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;

        public AdminSeederService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        public async Task SeedAdminUser()
        {
            // Create Admin role if it doesn't exist
            if (!await _roleManager.RoleExistsAsync("Admin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
                Console.WriteLine("✓ Admin role created");
            }

            // Create SuperAdmin role if it doesn't exist
            if (!await _roleManager.RoleExistsAsync("SuperAdmin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                Console.WriteLine("✓ SuperAdmin role created");
            }

            // Create default admin user
            var adminEmail = "admin@mind2deck.com";
            var adminUser = await _userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    EmailConfirmed = true,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                var result = await _userManager.CreateAsync(adminUser, "Admin@123");

                if (result.Succeeded)
                {
                    // Add to Admin and SuperAdmin roles
                    await _userManager.AddToRoleAsync(adminUser, "Admin");
                    await _userManager.AddToRoleAsync(adminUser, "SuperAdmin");

                    // Add claims
                    await _userManager.AddClaimAsync(adminUser, new Claim("Permission", "ViewAdminPanel"));
                    await _userManager.AddClaimAsync(adminUser, new Claim("Permission", "ManageUsers"));
                    await _userManager.AddClaimAsync(adminUser, new Claim("Permission", "ManageContent"));

                    Console.WriteLine("✓ Admin user created successfully!");
                    Console.WriteLine("  Email: admin@mind2deck.com");
                    Console.WriteLine("  Password: Admin@123");
                }
                else
                {
                    Console.WriteLine("✗ Failed to create admin user:");
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine($"  - {error.Description}");
                    }
                }
            }
            else
            {
                Console.WriteLine("✓ Admin user already exists");
            }
        }
    }
}
