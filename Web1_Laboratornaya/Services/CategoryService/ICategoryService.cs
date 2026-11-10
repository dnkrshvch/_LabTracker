using Web1_Laboratornaya.Domain.Entities;
using Web1_Laboratornaya.Domain.Models;

namespace Web1_Laboratornaya.Services.CategoryService
{
    public interface ICategoryService
    {
        /// <summary>
        /// Получение списка всех категорий
        /// </summary>
        /// <returns></returns>
        public Task<ResponseData<List<Category>>> GetCategoryListAsync();
    }
}