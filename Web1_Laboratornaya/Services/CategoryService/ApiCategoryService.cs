using Web1_Laboratornaya.Domain.Entities;
using Web1_Laboratornaya.Domain.Models;

namespace Web1_Laboratornaya.Services.CategoryService
{
    public class ApiCategoryService(HttpClient httpClient) : ICategoryService
    {
        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var result = await httpClient.GetAsync(httpClient.BaseAddress);
            if (result.IsSuccessStatusCode)
            {
                return await result.Content
                    .ReadFromJsonAsync<ResponseData<List<Category>>>();
            }
            ;
            var response = new ResponseData<List<Category>>
            { Success = false, ErrorMessage = "Ошибка чтения API" };
            return response;
        }
    }
}