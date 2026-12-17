using ConsoleApp11;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Net.Http.Json;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConsoleApp2
{
    internal class Service
    {
        const string baseUrl = "https://jsonplaceholder.typicode.com";
        private HttpClient _httpClient;
        private JsonSerializerOptions _jsonOptions;
        public Service()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(baseUrl);
            
                
                _jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        }
        public async Task<List<Todo>> GetTodosAsync()
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync("/Todos");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    List<Todo> todos = JsonSerializer.Deserialize<List<Todo>>(json);
                }
                else
                {
                    throw new Exception($"Error:{((int)response.StatusCode)}-{response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return null;
        }
        public async Task<List<User>> GetUsersAsync()
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync("/Users");
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    List<User> users = JsonSerializer.Deserialize<List<User>>(json);
                    return users;
                }
                else
                {
                    throw new Exception($"Error:{((int)response.StatusCode)}-{response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return null;
        }
        public async Task<User> FindUserByIdAsync (int id)
        {
            var response = await _httpClient.GetAsync($"/Users/{id}");
            if(!response.IsSuccessStatusCode)
            {
                return null; 
            }
            return await response.Content.ReadFromJsonAsync<User>();

        }
        public async Task<User> deleteUserAsync(int id)
        {
           using var response = await _httpClient.DeleteAsync($"/Users/{id}");
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            return await response.Content.ReadFromJsonAsync<User>();
        }
    }

}