namespace Newsly.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using Newsly.Data.Models;

    internal class CategoriesSeeder : ISeeder
    {
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext.Categories.Any())
            {
                return;
            }

            var categories = new[]
            {
                "България",
                "Свят",
                "Политика",
                "Бизнес",
                "Спорт",
                "Технологии",
                "Култура",
                "Здраве",
            };

            foreach (var categoryName in categories)
            {
                await dbContext.Categories.AddAsync(new Category { Name = categoryName });
            }
        }
    }
}
