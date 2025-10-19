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
    public static class GymDbContextSeeding
    {
        public static bool SeedData(GymDbContext dbContext)
        {
            try
            {
                var HasPlans = dbContext.Plans.Any();
                var HasCategories = dbContext.Categories.Any();
                if (HasPlans && HasCategories) return false;

                if (!HasPlans)
                {
                    var plans = LoadDataFromJsonFile<Plan>("Plans.json");
                    if (plans.Any())
                        dbContext.Plans.AddRange(plans);
                }

                if (!HasCategories)
                {
                    var categories = LoadDataFromJsonFile<Category>("Categories.json");
                    if (categories.Any())
                        dbContext.Categories.AddRange(categories);
                }

                return dbContext.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Failed : {ex}");
                return false;
            }

        }


        private static List<T> LoadDataFromJsonFile<T>(string fileName)
        {  
            var filePath = Path.Combine(Directory.GetCurrentDirectory() , "wwwroot\\Files" , fileName);
            if (!File.Exists(filePath)) throw new FileNotFoundException();

            string Data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<List<T>>(Data, options) ?? new List<T>();
        }
    }
}
