using GymManagementDAL.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Data.DataSeed
{
    public class IdentityDbContextSeeding
    {
        public static bool SeedData(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            try
            {
                var HasUser = userManager.Users.Any();
                var HasRole = roleManager.Roles.Any();
                if (HasUser && HasRole) return false;

                if (!HasRole)
                {
                    var Roles = new List<IdentityRole>()
                    {
                        new() { Name = "SuperAdmin" },
                        new() { Name = "Admin" },
                    };
                    foreach (var Role in Roles)
                    {
                        if (!roleManager.RoleExistsAsync(Role.Name!).Result)
                        {
                            roleManager.CreateAsync(Role).Wait();
                        }
                    }
                }

                if (!HasUser)
                {
                    var MainAdmin = new ApplicationUser()
                    {
                        FirstName = "Moaaz",
                        LastName = "Adly",
                        UserName = "MoaazAdly",
                        Email = "moaazadly@gmail.com",
                        PhoneNumber = "01066793389"
                    };
                    userManager.CreateAsync(MainAdmin, "P@ssw0rd").Wait();
                    userManager.AddToRoleAsync(MainAdmin, "SuperAdmin");

                    var Admin = new ApplicationUser()
                    {
                        FirstName = "Mohamed",
                        LastName = "Omar",
                        UserName = "MohamedOmar",
                        Email = "MohamedOmar@gmail.com",
                        PhoneNumber = "01066793567"
                    };
                    userManager.CreateAsync(Admin, "P@ssw0rd").Wait();
                    userManager.AddToRoleAsync(Admin, "Admin");

                }

                return true;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding data Failed {ex}");
                return false;
            }




        }
    }
}
