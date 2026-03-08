using System.Text.Json;
using UserCrudUI.Models;

namespace UserCrudUI.Services;

public class UserService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public UserService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<List<UserModel>> GetUsersAsync()
    {
        var client = _httpClientFactory.CreateClient("UserApi");

        var response = await client.GetAsync("/api/AppUsers/GetAll");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var users = JsonSerializer.Deserialize<List<UserModel>>(json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return users ?? new List<UserModel>();
    }

    public async Task<bool> CreateUserAsync(CreateUserModel model)
    {
        var client = _httpClientFactory.CreateClient("UserApi");

        var response = await client.PostAsJsonAsync("/api/AppUsers/CreateUser", model);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteUserAsync(Guid id)
    {
        var client = _httpClientFactory.CreateClient("UserApi");

        var response = await client.DeleteAsync($"/api/AppUsers/Delete/{id}");

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateUserAsync(UpdateUserModel model)
    {
        var client = _httpClientFactory.CreateClient("UserApi");

        var response = await client.PutAsJsonAsync($"/api/AppUsers/Update/{model.Id}", model);

        return response.IsSuccessStatusCode;
    }
}