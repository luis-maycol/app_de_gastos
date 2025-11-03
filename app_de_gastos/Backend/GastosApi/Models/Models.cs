namespace GastosApi.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    
    public ICollection<Transaccion> Transacciones { get; set; } = new List<Transaccion>();
}

public class Transaccion
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public TipoTransaccion Tipo { get; set; }
    public decimal Monto { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    
    public Usuario Usuario { get; set; } = null!;
}

public enum TipoTransaccion
{
    Ingreso,
    Egreso
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class TransaccionDto
{
    public int Id { get; set; }
    public TipoTransaccion Tipo { get; set; }
    public decimal Monto { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
}

public class RecomendacionAhorro
{
    public string Categoria { get; set; } = string.Empty;
    public decimal MontoTotal { get; set; }
    public decimal PorcentajeGasto { get; set; }
    public string Recomendacion { get; set; } = string.Empty;
    public string Nivel { get; set; } = string.Empty; // "success", "warning", "danger"
}

public class ResumenFinanciero
{
    public decimal TotalIngresos { get; set; }
    public decimal TotalEgresos { get; set; }
    public decimal Balance { get; set; }
    public List<RecomendacionAhorro> Recomendaciones { get; set; } = new();
    public Dictionary<string, decimal> GastosPorCategoria { get; set; } = new();
}
