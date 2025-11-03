using System.Net.Http.Json;
using System.Net.Http.Headers;
using Blazored.LocalStorage;
using GastosApp.Models;

namespace GastosApp.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;
    
    public event Action? OnAuthStateChanged;
    
    public AuthService(HttpClient httpClient, ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    public async Task<bool> IsAuthenticated()
    {
        var token = await _localStorage.GetItemAsync<string>("authToken");
        return !string.IsNullOrEmpty(token);
    }

    public async Task<Usuario?> GetCurrentUser()
    {
        var usuario = await _localStorage.GetItemAsync<Usuario>("currentUser");
        return usuario;
    }

    public async Task<LoginResponse?> Login(LoginRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/auth/login", request);
            
            if (response.IsSuccessStatusCode)
            {
                var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (loginResponse != null)
                {
                    await _localStorage.SetItemAsync("authToken", loginResponse.Token);
                    await _localStorage.SetItemAsync("currentUser", new Usuario
                    {
                        Id = loginResponse.UsuarioId,
                        Nombre = loginResponse.Nombre,
                        Email = loginResponse.Email
                    });
                    
                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new AuthenticationHeaderValue("Bearer", loginResponse.Token);
                    
                    OnAuthStateChanged?.Invoke();
                    return loginResponse;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error en login: {ex.Message}");
        }
        
        return null;
    }

    public async Task<LoginResponse?> Register(RegisterRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/auth/register", request);
            
            if (response.IsSuccessStatusCode)
            {
                var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (loginResponse != null)
                {
                    await _localStorage.SetItemAsync("authToken", loginResponse.Token);
                    await _localStorage.SetItemAsync("currentUser", new Usuario
                    {
                        Id = loginResponse.UsuarioId,
                        Nombre = loginResponse.Nombre,
                        Email = loginResponse.Email
                    });
                    
                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new AuthenticationHeaderValue("Bearer", loginResponse.Token);
                    
                    OnAuthStateChanged?.Invoke();
                    return loginResponse;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error en registro: {ex.Message}");
        }
        
        return null;
    }

    public async Task Logout()
    {
        await _localStorage.RemoveItemAsync("authToken");
        await _localStorage.RemoveItemAsync("currentUser");
        _httpClient.DefaultRequestHeaders.Authorization = null;
        OnAuthStateChanged?.Invoke();
    }

    public async Task InitializeAuth()
    {
        var token = await _localStorage.GetItemAsync<string>("authToken");
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
