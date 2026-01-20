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

        public async Task<List<Name>?> GetAllAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<Name>>(ApiUrl);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching names: {ex.Message}");
                return null;
            }
        }

        public async Task<Name?> GetByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Name>($"{ApiUrl}/{id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching name: {ex.Message}");
                return null;
            }
        }

        public async Task<Name?> AddAsync(Name name)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(ApiUrl, name);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<Name>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding name: {ex.Message}");
                return null;
            }
        }

        public async Task<Name?> UpdateAsync(int id, Name name)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{ApiUrl}/{id}", name);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<Name>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating name: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{ApiUrl}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting name: {ex.Message}");
                return false;
            }
        }
    }
}
