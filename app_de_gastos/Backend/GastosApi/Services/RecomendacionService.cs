using Microsoft.EntityFrameworkCore;
using GastosApi.Data;
using GastosApi.Models;

namespace GastosApi.Services;

public class RecomendacionService
{
    private readonly AppDbContext _context;

    public RecomendacionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ResumenFinanciero> ObtenerResumenYRecomendaciones(int usuarioId, int meses = 1)
    {
        var fechaInicio = DateTime.UtcNow.AddMonths(-meses);
        
        var transacciones = await _context.Transacciones
            .Where(t => t.UsuarioId == usuarioId && t.Fecha >= fechaInicio)
            .ToListAsync();

        var ingresos = transacciones.Where(t => t.Tipo == TipoTransaccion.Ingreso).Sum(t => t.Monto);
        var egresos = transacciones.Where(t => t.Tipo == TipoTransaccion.Egreso).Sum(t => t.Monto);
        
        var gastosPorCategoria = transacciones
            .Where(t => t.Tipo == TipoTransaccion.Egreso)
            .GroupBy(t => t.Categoria)
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Monto));

        var recomendaciones = GenerarRecomendaciones(ingresos, egresos, gastosPorCategoria);

        return new ResumenFinanciero
        {
            TotalIngresos = ingresos,
            TotalEgresos = egresos,
            Balance = ingresos - egresos,
            GastosPorCategoria = gastosPorCategoria,
            Recomendaciones = recomendaciones
        };
    }

    private List<RecomendacionAhorro> GenerarRecomendaciones(
        decimal ingresos, 
        decimal egresos, 
        Dictionary<string, decimal> gastosPorCategoria)
    {
        var recomendaciones = new List<RecomendacionAhorro>();

        if (ingresos == 0)
        {
            recomendaciones.Add(new RecomendacionAhorro
            {
                Categoria = "General",
                Recomendacion = "Registra tus ingresos para obtener recomendaciones personalizadas.",
                Nivel = "warning"
            });
            return recomendaciones;
        }

        // Análisis de balance general
        var tasaAhorro = (ingresos - egresos) / ingresos * 100;
        
        if (tasaAhorro < 10)
        {
            recomendaciones.Add(new RecomendacionAhorro
            {
                Categoria = "Balance General",
                MontoTotal = egresos,
                PorcentajeGasto = (egresos / ingresos * 100),
                Recomendacion = $"?? Tu tasa de ahorro es del {tasaAhorro:F1}%. Se recomienda ahorrar al menos el 20% de tus ingresos.",
                Nivel = "danger"
            });
        }
        else if (tasaAhorro < 20)
        {
            recomendaciones.Add(new RecomendacionAhorro
            {
                Categoria = "Balance General",
                MontoTotal = ingresos - egresos,
                PorcentajeGasto = tasaAhorro,
                Recomendacion = $"?? Tu tasa de ahorro es del {tasaAhorro:F1}%. ¡Intenta llegar al 20% para mejorar tu salud financiera!",
                Nivel = "warning"
            });
        }
        else
        {
            recomendaciones.Add(new RecomendacionAhorro
            {
                Categoria = "Balance General",
                MontoTotal = ingresos - egresos,
                PorcentajeGasto = tasaAhorro,
                Recomendacion = $"? ¡Excelente! Estás ahorrando el {tasaAhorro:F1}% de tus ingresos. ¡Sigue así!",
                Nivel = "success"
            });
        }

        // Análisis por categoría
        foreach (var categoria in gastosPorCategoria)
        {
            var porcentaje = (categoria.Value / ingresos) * 100;
            
            var limites = ObtenerLimitesCategoria(categoria.Key);
            
            if (porcentaje > limites.Maximo)
            {
                recomendaciones.Add(new RecomendacionAhorro
                {
                    Categoria = categoria.Key,
                    MontoTotal = categoria.Value,
                    PorcentajeGasto = porcentaje,
                    Recomendacion = $"?? Gastas {porcentaje:F1}% de tus ingresos en {categoria.Key}. Se recomienda no superar el {limites.Maximo}%. Considera reducir ${categoria.Value - (ingresos * limites.Maximo / 100):F2}",
                    Nivel = "danger"
                });
            }
            else if (porcentaje > limites.Recomendado)
            {
                recomendaciones.Add(new RecomendacionAhorro
                {
                    Categoria = categoria.Key,
                    MontoTotal = categoria.Value,
                    PorcentajeGasto = porcentaje,
                    Recomendacion = $"?? Gastas {porcentaje:F1}% en {categoria.Key}. Lo ideal es mantenerlo bajo el {limites.Recomendado}%.",
                    Nivel = "warning"
                });
            }
        }

        // Recomendación si no hay suficientes categorías
        if (gastosPorCategoria.Count < 3 && egresos > 0)
        {
            recomendaciones.Add(new RecomendacionAhorro
            {
                Categoria = "Organización",
                Recomendacion = "?? Categoriza mejor tus gastos para obtener recomendaciones más específicas.",
                Nivel = "warning"
            });
        }

        return recomendaciones;
    }

    private (decimal Recomendado, decimal Maximo) ObtenerLimitesCategoria(string categoria)
    {
        return categoria.ToLower() switch
        {
            "vivienda" or "alquiler" or "hipoteca" => (30m, 40m),
            "alimentación" or "comida" or "supermercado" => (15m, 20m),
            "transporte" or "gasolina" or "combustible" => (10m, 15m),
            "entretenimiento" or "ocio" or "diversión" => (5m, 10m),
            "servicios" or "utilidades" => (10m, 15m),
            "salud" or "medicina" => (5m, 10m),
            "educación" => (5m, 10m),
            "ropa" or "vestimenta" => (3m, 7m),
            "deudas" or "préstamos" => (10m, 20m),
            _ => (10m, 15m)
        };
    }
}
