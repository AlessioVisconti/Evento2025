using Back_U2_W3_D5_Evento.Exeptions;
using Back_U2_W3_D5_Evento.Model.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
/*ACCOUNT SUPERADMIN
 id: alessio@gmail.com
 PW: Berlusconi12345!
per altri account vedere nel db
 */
namespace Back_U2_W3_D5_Evento.Helpers
{
    public static class DbHelper
    {

        public static async Task InitializeDatabaseAsync<T>(WebApplication app) where T : DbContext
        {
            try
            {
                IServiceProvider services = app.Services;

                await RunMigrationAsync<T>(services);
                await SeedRoles(services);
                await SeedAdmin(services);
            }
            catch
            {
                throw;
            }
        }
        private static async Task RunMigrationAsync<T>(IServiceProvider services) where T : DbContext
        {
            try
            {
                using var scope = services.CreateAsyncScope();

                var dbContext = scope.ServiceProvider.GetRequiredService<T>();

                await dbContext.Database.MigrateAsync();
            }
            catch
            {
                throw;
            }
        }

        private static async Task SeedRoles(IServiceProvider services)
        {
            try
            {
                using var scope = services.CreateAsyncScope();

                RoleManager<IdentityRole> roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                bool superAdminRoleExists = await roleManager.RoleExistsAsync(StringConstants.SuperAdminRole);

                IdentityRole? superAdminRole = null;
                IdentityRole? userRole = null;

                if (!superAdminRoleExists)
                {
                    superAdminRole = new IdentityRole()
                    {

                        Name = StringConstants.SuperAdminRole,

                    };

                    IdentityResult superAdminRoleCreated = await roleManager.CreateAsync(superAdminRole);

                    if (!superAdminRoleCreated.Succeeded)
                    {
                        throw new DbInitilizationException("Errore durante la creazione del ruolo SuperAdmin");
                    }
                }

                bool userRoleExists = await roleManager.RoleExistsAsync(StringConstants.UserRole);

                if (!userRoleExists)
                {
                    userRole = new IdentityRole()
                    {

                        Name = StringConstants.UserRole,

                    };

                    IdentityResult userRoleCreated = await roleManager.CreateAsync(userRole);

                    if (!userRoleCreated.Succeeded)
                    {
                        if (superAdminRole != null)
                        {
                            await roleManager.DeleteAsync(superAdminRole);
                        }
                        throw new DbInitilizationException("Errore durante la creazione del ruolo User");
                    }
                }

            }
            catch
            {
                throw;
            }
        }

        private static async Task SeedAdmin(IServiceProvider services)
        {
            try
            {
                using var scope = services.CreateAsyncScope();

                UserManager<ApplicationUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                ApplicationUser? existingSuperAdmin = await userManager.FindByEmailAsync(StringConstants.SaEmail);

                if (existingSuperAdmin == null)
                {
                    ApplicationUser superAdmin = new ApplicationUser()
                    {
                        Active = true,
                        DateOfBirth = new DateOnly(2002, 6, 6),
                        FirstName = "Alessio",
                        LastName = "Visconti",
                        Email = StringConstants.SaEmail,
                        UserName = "sa",
                        CreatedAt = DateTime.Now
                    };

                    IdentityResult userCreated = await userManager.CreateAsync(superAdmin, "Berlusconi12345!");

                    if (!userCreated.Succeeded)
                    {
                        throw new DbInitilizationException("Errore durante la creazione dell'utente SuperAdmin");
                    }

                    IdentityResult roleAssigned = await userManager.AddToRoleAsync(superAdmin, StringConstants.SuperAdminRole);

                    if (!roleAssigned.Succeeded)
                    {
                        await userManager.DeleteAsync(superAdmin);
                        throw new DbInitilizationException("Errore durante l'assegnamento del ruolo all'utente");
                    }
                }

            }
            catch
            {
                throw;
            }
        }
    }
}
