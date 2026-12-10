using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Marketplace.Shared.DTOs;

namespace Marketplace.WPF;

public static class ApiService
{
    private static readonly HttpClient client = new HttpClient
    {
        BaseAddress = new Uri("http://localhost:5000/api/")
    };

    public static string? Token { get; private set; }
    public static string? Login { get; private set; }
    public static string? Role { get; private set; }

    public static bool IsLoggedIn => Token != null;
    public static bool IsAdmin => Role == "Администратор";

    public static void SetUser(TokenDto dto)
    {
        Token = dto.Token;
        Login = dto.Login;
        Role = dto.Role;
    }

    public static void Logout()
    {
        Token = null;
        Login = null;
        Role = null;
    }

    public static async Task<T> Get<T>(string url)
    {
        HttpResponseMessage response = await Send(HttpMethod.Get, url, null);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    public static async Task<T> Post<T>(string url, object? data)
    {
        HttpResponseMessage response = await Send(HttpMethod.Post, url, data);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    public static async Task Post(string url, object? data = null)
    {
        await Send(HttpMethod.Post, url, data);
    }

    public static async Task Put(string url, object? data = null)
    {
        await Send(HttpMethod.Put, url, data);
    }

    public static async Task Patch(string url)
    {
        await Send(HttpMethod.Patch, url, null);
    }

    public static async Task Delete(string url)
    {
        await Send(HttpMethod.Delete, url, null);
    }

    private static async Task<HttpResponseMessage> Send(HttpMethod method, string url, object? data)
    {
        HttpRequestMessage request = new HttpRequestMessage(method, url);
        if (data != null)
            request.Content = JsonContent.Create(data);
        if (Token != null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);

        HttpResponseMessage response;
        try
        {
            response = await client.SendAsync(request);
        }
        catch (HttpRequestException)
        {
            throw new Exception("Не удалось подключиться к серверу. Проверьте, что запущен Marketplace.API");
        }

        if (response.IsSuccessStatusCode)
            return response;

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            throw new Exception("Нужно войти в аккаунт");
        if (response.StatusCode == HttpStatusCode.Forbidden)
            throw new Exception("Недостаточно прав");

        string text = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(text) || text.StartsWith("{"))
            text = "Ошибка сервера: " + (int)response.StatusCode;
        throw new Exception(text);
    }
}
