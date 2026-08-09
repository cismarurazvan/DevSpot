using Microsoft.AspNetCore.Identity;
using DevSpot.Constants;
using Microsoft.Identity.Client;


namespace DevSpot.Data
{
    public class UserSeeder
    {
        public static async Task SeedUsersAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
     

            await CreateUserWithRole(userManager, "admin@devsport.com", "Admin@123", Roles.Admin);
            await CreateUserWithRole(userManager, "jobseeker@devsport.com", "JobSeeker@123", Roles.JobSeeker);
            await CreateUserWithRole(userManager, "employer@devsport.com", "Employer@123", Roles.Employer);
        }




            public static async Task CreateUserWithRole(
                    UserManager<ApplicationUser> userManager,
                    string email,
                    string password,
                    string role)
            {
                if (await userManager.FindByEmailAsync(email) == null)
                {
                    var trimmedEmail = email?.Trim();
                    var user = new ApplicationUser
                    {
                        UserName = trimmedEmail,
                        Email = trimmedEmail,
                        EmailConfirmed = true
                    };
                    var result = await userManager.CreateAsync(user , password);
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user , role);
                    }
                    else
                    {
                        throw new Exception($"Failed to create user {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
            }
        }
}
