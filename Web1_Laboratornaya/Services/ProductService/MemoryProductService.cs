//using Web1_Laboratornaya.Domain.Entities;
//using Web1_Laboratornaya.Domain.Models;
//using Web1_Laboratornaya.Services.CategoryService;

//namespace Web1_Laboratornaya.Services.ProductService
//{
//    public class MemoryProductService : IProductService
//    {
//        List<Dish> _dishes;
//        List<Category> _categories;
//        IConfiguration _config;

//        public MemoryProductService(
//            IConfiguration config,
//            ICategoryService categoryService)
//        {
//            _config = config;
//            _categories = categoryService.GetCategoryListAsync()
//                                         .Result
//                                         .Data;
//            SetupData();
//        }

//        /// <summary>
//        /// Инициализация списков
//        /// </summary>
//        private void SetupData()
//        {
//            _dishes = new List<Dish>
//            {
//                new Dish {Id = 1, Name="Суп-харчо",
//                    Description="Очень острый, невкусный",
//                    Calories =200, Image="Images/Суп.jpg",
//                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("soups")).Id},
//                new Dish { Id = 2, Name="Борщ",
//                    Description="Много сала, без сметаны",
//                    Calories =330, Image="Images/Борщ.jpg",
//                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("soups")).Id},
//                new Dish { Id = 3, Name="Котлета пожарская",
//                    Description="Хлеб - 80%, Морковь - 20%",
//                    Calories =635, Image="Images/Котлета.jpg",
//                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("main-dishes")).Id},
//                new Dish { Id = 4, Name="Макароны по-флотски",
//                    Description="С охотничьей колбаской",
//                    Calories =524, Image="Images/Макароны.jpg",
//                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("main-dishes")).Id},
//                new Dish { Id = 5, Name="Компот",
//                    Description="Быстро растворимый, 2 литра",
//                    Calories =180, Image="Images/Компот.jpg",
//                    CategoryId= _categories.Find(c=>c.NormalizedName.Equals("drinks")).Id}
//            };
//        }

//        public Task<ResponseData<ListModel<Dish>>> GetProductListAsync(
//     string? categoryNormalizedName,
//     int pageNo = 1)
//        {
//            // Создать объект результата
//            var result = new ResponseData<ListModel<Dish>>();

//            // Id категории для фильтрации
//            int? categoryId = null;

//            // если требуется фильтрация, то найти Id категории
//            // с заданным categoryNormalizedName
//            if (categoryNormalizedName != null)
//                categoryId = _categories
//                    .Find(c => c.NormalizedName.Equals(categoryNormalizedName))
//                    ?.Id;

//            // Выбрать объекты, отфильтрованные по Id категории,
//            // если этот Id имеется
//            var data = _dishes
//                .Where(d => categoryId == null || d.CategoryId.Equals(categoryId))?
//                .ToList();

//            // получить размер страницы из конфигурации
//            int pageSize = _config.GetSection("ItemsPerPage").Get<int>();
//            // получить общее количество страниц
//            int totalPages = (int)Math.Ceiling(data.Count / (double)pageSize);
//            // получить данные страницы
//            var listData = new ListModel<Dish>()
//            {
//                Items = data.Skip((pageNo - 1) * pageSize).Take(pageSize).ToList(),
//                CurrentPage = pageNo,
//                TotalPages = totalPages
//            };
//            // поместить данные в объект результата
//            result.Data = listData;

//            // Если список пустой
//            if (data.Count == 0)
//            {
//                result.Success = false;
//                result.ErrorMessage = "Нет объектов в выбранной категории";
//            }
//            // Вернуть результат
//            return Task.FromResult(result);
//        }

//        public Task<ResponseData<Dish>> GetProductByIdAsync(int id)
//        {
//            throw new NotImplementedException();
//        }

//        public Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
//        {
//            throw new NotImplementedException();
//        }

//        public Task DeleteProductAsync(int id)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}