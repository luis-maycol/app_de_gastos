using System.Net.Http.Json;
using GastosApp.Models;

namespace GastosApp.Services;

public class TransaccionService
{
    private readonly HttpClient _httpClient;

    public TransaccionService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<TransaccionDto>> GetTransacciones()
    {
        try
        {
            var transacciones = await _httpClient.GetFromJsonAsync<List<TransaccionDto>>("/api/transacciones");
            return transacciones ?? new List<TransaccionDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al obtener transacciones: {ex.Message}");
            return new List<TransaccionDto>();
        }
    }

    public async Task<TransaccionDto?> GetTransaccion(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<TransaccionDto>($"/api/transacciones/{id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al obtener transacción: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> CreateTransaccion(TransaccionDto transaccion)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/transacciones", transaccion);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al crear transacción: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> UpdateTransaccion(int id, TransaccionDto transaccion)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"/api/transacciones/{id}", transaccion);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al actualizar transacción: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> DeleteTransaccion(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/api/transacciones/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al eliminar transacción: {ex.Message}");
            return false;
        }
    }
}
