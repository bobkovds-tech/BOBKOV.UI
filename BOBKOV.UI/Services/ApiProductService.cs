using System.Text.Json;

namespace BOBKOV.UI.Services
{
    public class ApiProductService(HttpClient httpClient) : IProductService
    {
        public async Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
        {
            var serializerOptions = new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            // Подготовить объект, возвращаемый методом 
            var responseData = new ResponseData<Dish>();

            // Послать запрос к API для сохранения объекта 
            var response = await httpClient.PostAsJsonAsync(httpClient.BaseAddress,
        product);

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
                    RequestUri = new Uri($"{httpClient.BaseAddress.AbsoluteUri}/{dish.Id}")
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

        Task IProductService.DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseData<Dish>> GetProductByIdAsync(int id)
        {
            var response = await httpClient.GetAsync($"{httpClient.BaseAddress}/{id}");

            if (response.IsSuccessStatusCode)
            {
                // Десериализуем напрямую в Dish
                var dish = await response.Content.ReadFromJsonAsync<Dish>();

                return new ResponseData<Dish>
                {
                    Data = dish,
                    Success = true
                };
            }

            return new ResponseData<Dish>
            {
                Success = false,
                ErrorMessage = $"Товар с ID {id} не найден"
            };
        }

        public async Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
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
                return await result.Content.ReadFromJsonAsync<ResponseData<ListModel<Dish>>>();
            }
            ;

            var response = new ResponseData<ListModel<Dish>>
            { Success = false, ErrorMessage = "Ошибка чтения API" };
            return response;
        }

        Task IProductService.UpdateProductAsync(int id, Dish product, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }
    }
}
