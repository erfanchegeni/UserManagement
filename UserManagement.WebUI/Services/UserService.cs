using System.Net.Http.Json;
using UserManagement.WebUI.Models;

namespace UserManagement.WebUI.Services;


public class UserService
{
    private readonly HttpClient _http;
    private readonly string _baseUrl = "https://localhost:7166/api"; // آدرس API 

    public UserService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<UserDto>> GetAllUsersAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<List<UserDto>>($"{_baseUrl}/users")
                ?? new List<UserDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return new List<UserDto>();
        }
    }

    public async Task<UserDto?> GetUserByIdAsync(Guid id)
    {
        return await _http.GetFromJsonAsync<UserDto>($"{_baseUrl}/users/{id}");
    }

    public async Task<List<UserDto>> SearchUsersAsync(string keyword)
    {
        return await _http.GetFromJsonAsync<List<UserDto>>($"{_baseUrl}/users/search?keyword={keyword}")
            ?? new List<UserDto>();
    }

    public async Task<bool> CreateUserAsync(CreateUserDto user)
    {
        var response = await _http.PostAsJsonAsync($"{_baseUrl}/users", user);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateUserAsync(UpdateUserDto user)
    {
        var response = await _http.PutAsJsonAsync($"{_baseUrl}/users", user);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteUserAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"{_baseUrl}/users/{id}");
        return response.IsSuccessStatusCode;
    }
}

