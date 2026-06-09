namespace BOBKOV.UI.Services
{
    public class MemoryProductService : IProductService
    {
        private readonly ICategoryService _categoryService;
        private readonly IConfiguration _config;

        List<Dish> _dishes;
        List<Category> _categories;

        public MemoryProductService(IConfiguration config, ICategoryService categoryService)
        {
            _categories = categoryService.GetCategoryListAsync().Result.Data;
            _config = config;
            SetupData();
        }

        /// <summary> 
        /// Инициализация списков 
        /// </summary> 
        private void SetupData()
        {
            _dishes = new List<Dish>
            {
                new Dish {Id = 1, Name="Суп-харчо",
                    Description="Очень вкусный, острый",
                    Calories =200, Image="https://localhost:7001/Images/Суп.jpg",
                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("soups")).Id},
                new Dish { Id = 2, Name="Борщ",
                    Description="Со сметаной и говядиной",
                    Calories =330, Image="https://localhost:7001/Images/Борщ.jpg",
                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("soups")).Id},
                new Dish { Id = 3, Name="Котлета",
                    Description="Много мяса, с сыром",
                    Calories =635, Image="https://localhost:7001/Images/Котлета.jpg",
                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("main-dishes")).Id},
                new Dish { Id = 4, Name="Макароны по-флотски",
                    Description="Классические с зеленью",
                    Calories =525, Image="https://localhost:7001/Images/Макароны.jpg",
                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("main-dishes")).Id},
                new Dish { Id = 5, Name="Компот",
                    Description="Вишневый с детства",
                    Calories =180, Image="https://localhost:7001/Images/Компот.jpg",
                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("drinks")).Id}
            };
        }

        public Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
        {
            // Создать объект результата 
            var result = new ResponseData<ListModel<Dish>>();

            // Id категории для фильрации 
            int? categoryId = null;

            // Если требуется фильтрация, то найти Id категории с заданным categoryNormalizedName 
            if (categoryNormalizedName != null)
                categoryId = _categories.Find(c => c.NormalizedName.Equals(categoryNormalizedName))?.Id;

            // Выбрать объекты, отфильтрованные по Id категории, если этот Id имеется 
            var data = _dishes.Where(d => categoryId == null || d.CategoryId.Equals(categoryId))?.ToList();

            // получить размер страницы из конфигурации 
            int pageSize = _config.GetSection("ItemsPerPage").Get<int>();

            // получить общее количество страниц 
            int totalPages = (int)Math.Ceiling(data.Count / (double)pageSize);

            // получить данные страницы 
            var listData = new ListModel<Dish>()
            {
                Items = data.Skip((pageNo - 1) * pageSize).Take(pageSize).ToList(),
                CurrentPage = pageNo,
                TotalPages = totalPages
            };

            // поместить данные в объект результата 
            result.Data = listData;

            // Если список пустой 
            if (data.Count == 0)
            {
                result.Success = false;
                result.ErrorMessage = "Нет объектов в выбраннной категории";
            }

            // Вернуть результат 
            return Task.FromResult(result);
        }


        public Task<ResponseData<Dish>> GetProductByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }

        public Task DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }
    }
}
