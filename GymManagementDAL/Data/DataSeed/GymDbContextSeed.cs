using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymManagementDAL.Data.DataSeed
{
    public static class GymDbContextSeed
    {
        public static bool SeedData (GYMDbContext dbcontext)
        {
            try
            {
                var HasPlans = dbcontext.Plans.Any();
                var HasCategories = dbcontext.Categorys.Any();
                if (HasPlans && HasCategories) return false;

                if (!HasPlans)
                {
                    var Plans = LoadDataFromJsinFile<Plan>("plans.json");
                    if (Plans.Any())
                        dbcontext.AddRange(Plans);
                }
                if (!HasCategories)
                {
                    var Categories = LoadDataFromJsinFile<Category>("categories.json");
                    if (Categories.Any())
                        dbcontext.AddRange(Categories);
                }
                return dbcontext.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Failed {ex}");
                return false;
            }
        }

        private static List<T> LoadDataFromJsinFile<T> (string FileName)
        {
            var FilePath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot//Files", FileName);
            if (!File.Exists(FilePath)) throw new FileNotFoundException();
            string Data = File.ReadAllText(FilePath);
            var Option = new JsonSerializerOptions()
            {

                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<List<T>>(Data , Option)?? new List<T>();

        }




    }
}
