using NameListClient.Models;
using System.Net.Http.Json;

namespace NameListClient.Services
{
    public class NameService
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://localhost:7000/api/names";

        public NameService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ApiResult<List<Name>>> GetAllAsync()
        {
            try
            {
                var names = await _httpClient.GetFromJsonAsync<List<Name>>(ApiUrl);
                return new ApiResult<List<Name>> { Data = names, Success = true };
            }
            catch (Exception ex)
            {
                return new ApiResult<List<Name>> { Success = false, Error = $"Error loading names: {ex.Message}" };
            }
        }

        public async Task<ApiResult<Name>> GetByIdAsync(int id)
        {
            try
            {
                var name = await _httpClient.GetFromJsonAsync<Name>($"{ApiUrl}/{id}");
                return new ApiResult<Name> { Data = name, Success = true };
            }
            catch (Exception ex)
            {
                return new ApiResult<Name> { Success = false, Error = $"Error loading name: {ex.Message}" };
            }
        }

        public async Task<ApiResult<Name>> AddAsync(Name name)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(ApiUrl, name);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<Name>();
                return new ApiResult<Name> { Data = result, Success = true };
            }
            catch (Exception ex)
            {
                return new ApiResult<Name> { Success = false, Error = $"Error adding name: {ex.Message}" };
            }
        }

        public async Task<ApiResult<List<Name>>> AddRangeAsync()
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"{ApiUrl}/add_dummy", new { });
                response.EnsureSuccessStatusCode();
                return new ApiResult<List<Name>> { Success = true };
            }
            catch (Exception ex)
            {
                return new ApiResult<List<Name>> { Success = false, Error = $"Error adding names: {ex.Message}" };
            }
        }
        public async Task<ApiResult<Name>> UpdateAsync(int id, Name name)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{ApiUrl}/{id}", name);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<Name>();
                return new ApiResult<Name> { Data = result, Success = true };
            }
            catch (Exception ex)
            {
                return new ApiResult<Name> { Success = false, Error = $"Error updating name: {ex.Message}" };
            }
        }

        public async Task<ApiResult<bool>> DeleteAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{ApiUrl}/{id}");
                response.EnsureSuccessStatusCode();
                return new ApiResult<bool> { Data = true, Success = true };
            }
            catch (Exception ex)
            {
                return new ApiResult<bool> { Success = false, Error = $"Error deleting name: {ex.Message}" };
            }
        }
    }
}
