using AppIdentity.Dtos;
using DualAuthForNextJs.Entities;
using Microsoft.AspNetCore.Identity;

namespace AppIdentity.Services
{
    public class DbSeeder
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<DbSeeder> _logger;

        public DbSeeder(
            RoleManager<AppRole> roleManager,
            UserManager<AppUser> userManager,
            ILogger<DbSeeder> logger)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            await SeedRolesAsync();
            await SeedUsersAsync();
        }

        // ── Roles ──────────────────────────────────────────────────────────────

        private async Task SeedRolesAsync()
        {
            //string[] roles = ["Admin", "Manager", "User"];
            List<string> roles = new List<string> { "Admin", "Manager", "User" };

            foreach (var role in roles)
            {
                if (await _roleManager.RoleExistsAsync(role))
                    continue;

                var result = await _roleManager.CreateAsync(new AppRole{ Name = role, NormalizedName = role.ToUpper() });

                if (result.Succeeded)
                    _logger.LogInformation("Created role: {Role}", role);
                else
                    LogErrors(result, $"creating role '{role}'");
            }
        }

        // ── Users ──────────────────────────────────────────────────────────────

        private async Task SeedUsersAsync()
        {
            
            await SeedUserAsync(new SeedUserDto
            {
                Email = "admin@example.com",
                UserName = "admin",
                DisplayName = "System Admin",
                Password = "Admin@123456!",
                Roles = new List<string>() { "Admin" }
            });

            await SeedUserAsync(new SeedUserDto
            {
                Email = "manager@example.com",
                UserName = "manager",
                DisplayName = "Manager One",
                Password = "Manager@123456!",
                Roles = new List<string>() { "Manager" }
            });

            await SeedUserAsync(new SeedUserDto
            {
                Email = "user@example.com",
                UserName = "user",
                DisplayName = "Regular User",
                Password = "User@123456!",
                Roles = new List<string>() { "User" }
            });
        }

        private async Task SeedUserAsync(SeedUserDto dto)
        {
            // Skip if user already exists
            if (await _userManager.FindByEmailAsync(dto.Email) is not null)
                return;

            var user = new AppUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
                //DisplayName = dto.DisplayName,
                EmailConfirmed = true  
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
            {
                LogErrors(result, $"creating user '{dto.Email}'");
                return;
            }

            _logger.LogInformation("Created user: {Email}", dto.Email);

            // Assign roles
            foreach (var role in dto.Roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    _logger.LogWarning("Role '{Role}' does not exist — skipping for {Email}", role, dto.Email);
                    continue;
                }

                var addRoleResult = await _userManager.AddToRoleAsync(user, role);

                if (addRoleResult.Succeeded)
                    _logger.LogInformation("Assigned role '{Role}' to {Email}", role, dto.Email);
                else
                    LogErrors(addRoleResult, $"assigning role '{role}' to '{dto.Email}'");
            }
        }

        // ── Helpers ────────────────────────────────────────────────────────────

        private void LogErrors(IdentityResult result, string context)
        {
            foreach (var error in result.Errors)
                _logger.LogError("Error {context}: [{Code}] {Description}", context, error.Code, error.Description);
        }
        }
    }
