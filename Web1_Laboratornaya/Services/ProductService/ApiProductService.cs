using System.Text.Json;
using Web1_Laboratornaya.Domain.Entities;
using Web1_Laboratornaya.Domain.Models;

namespace Web1_Laboratornaya.Services.ProductService
{
    public class ApiProductService(HttpClient httpClient) : IProductService
    {
        public async Task<ResponseData<ListModel<Dish>>>
            GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
        {
            var uri = httpClient.BaseAddress;
            var queryData = new Dictionary<string, string>();
            queryData.Add("pageNo", pageNo.ToString());
            if (!String.IsNullOrEmpty(categoryNormalizedName))
            {
                queryData.Add("category", categoryNormalizedName);
            }
            var query = QueryString.Create(queryData);

            var result = await httpClient.GetAsync(uri + query.Value);
            if (result.IsSuccessStatusCode)
            {
                return await result.Content
                    .ReadFromJsonAsync<ResponseData<ListModel<Dish>>>();
            }
            ;
            var response = new ResponseData<ListModel<Dish>>
            { Success = false, ErrorMessage = "Ошибка чтения API" };
            return response;
        }

        public async Task<ResponseData<Dish>> GetProductByIdAsync(int id)
        {
            var result = await httpClient.GetAsync(id.ToString());
            if (result.IsSuccessStatusCode)
            {
                var dish = await result.Content.ReadFromJsonAsync<Dish>();
                return new ResponseData<Dish> { Data = dish };
            }
            return new ResponseData<Dish>
            { Success = false, ErrorMessage = "Ошибка чтения API" };
        }

        public async Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
        {
            var response = await httpClient.PutAsJsonAsync(id.ToString(), product);
            if (response.IsSuccessStatusCode && formFile != null)
            {
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri($"{httpClient.BaseAddress.AbsoluteUri}{id}")
                };
                var content = new MultipartFormDataContent();
                content.Add(new StreamContent(formFile.OpenReadStream()), "image", formFile.FileName);
                request.Content = content;
                await httpClient.SendAsync(request);
            }
        }

        public async Task DeleteProductAsync(int id)
        {
            await httpClient.DeleteAsync(id.ToString());
        }

        public async Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
        {
            var serializerOptions = new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            // Подготовить объект, возвращаемый методом
            var responseData = new ResponseData<Dish>();
            // Послать запрос к API для сохранения объекта
            var response = await httpClient.PostAsJsonAsync(httpClient.BaseAddress, product, serializerOptions);
            if (!response.IsSuccessStatusCode)
            {
                responseData.Success = false;
                responseData.ErrorMessage = $"Не удалось создать объект: {response.StatusCode}";
                return responseData;
            }
            // Если файл изображения передан клиентом
            if (formFile != null)
            {
                // получить созданный объект из ответа Api-сервиса
                var dish = await response.Content.ReadFromJsonAsync<Dish>();
                // создать объект запроса
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri($"{httpClient.BaseAddress.AbsoluteUri}{dish.Id}")
                };
                // Создать контент типа multipart form-data
                var content = new MultipartFormDataContent();
                // создать потоковый контент из переданного файла
                var streamContent = new StreamContent(formFile.OpenReadStream());
                // добавить потоковый контент в общий контент по именем "image"
                content.Add(streamContent, "image", formFile.FileName);
                // поместить контент в запрос
                request.Content = content;
                // послать запрос к Api-сервису
                response = await httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    responseData.Success = false;
                    responseData.ErrorMessage = $"Не удалось сохранить изображение: {response.StatusCode}";
                }
            }
            return responseData;
        }
    }
}