using System.Net.Http.Json;
using GastosApp.Models;

namespace GastosApp.Services;

public class RecomendacionService
{
    private readonly HttpClient _httpClient;

    public RecomendacionService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ResumenFinanciero?> GetResumenYRecomendaciones(int meses = 1)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<ResumenFinanciero>($"/api/recomendaciones?meses={meses}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al obtener recomendaciones: {ex.Message}");
            return null;
        }
    }
}
