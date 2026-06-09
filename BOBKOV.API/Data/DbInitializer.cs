using BOBKOV.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BOBKOV.API.Data
{
    public static class DbInitializer
    {
        public static async Task SetupData(WebApplication app)
        {
            // Получение контекста БД 
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (!db.Categories.Any())
            {
                List<Category> categories = [
                    new Category {Name="Стартеры", NormalizedName="starters"},
                    new Category {Name="Салаты", NormalizedName="salads"},
                    new Category {Name="Супы", NormalizedName="soups"},
                    new Category {Name="Основные блюда", NormalizedName="main-dishes"},
                    new Category {Name="Напитки", NormalizedName="drinks"},
                    new Category {Name="Десерты", NormalizedName="desserts"}
            ];
                await db.Categories.AddRangeAsync(categories);
                await db.SaveChangesAsync();
            }

            if (!db.Dishes.Any())
            {
                var _categories = db.Categories.AsNoTracking().ToList();
                var _dishes = new List<Dish>
            {
                new Dish { Name="Суп-харчо",
                    Description="Очень вкусный, острый",
                    Calories =200, Image="https://localhost:7002/Images/Суп.jpg",
                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("soups")).Id},
                new Dish { Name="Борщ",
                    Description="Со сметаной и говядиной",
                    Calories =330, Image="https://localhost:7002/Images/Борщ.jpg",
                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("soups")).Id},
                new Dish { Name="Котлета",
                    Description="Много мяса, с сыром",
                    Calories =635, Image="https://localhost:7002/Images/Котлета.jpg",
                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("main-dishes")).Id},
                new Dish { Name="Макароны по-флотски",
                    Description="Классические с зеленью",
                    Calories =525, Image="https://localhost:7002/Images/Макароны.jpg",
                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("main-dishes")).Id},
                new Dish { Name="Компот",
                    Description="Вишневый с детства",
                    Calories =180, Image="https://localhost:7002/Images/Компот.jpg",
                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("drinks")).Id}
            };
                await db.Dishes.AddRangeAsync(_dishes);
                await db.SaveChangesAsync();
            }
        }
    }
}
