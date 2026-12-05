namespace DulcePimentonApp.Models;

public class Pedido
{
    public string CodigoOrden { get; set; } = string.Empty;
    public string NombreCliente { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string ModalidadEntrega { get; set; } = "Retiro en stand (Feria UTH)";
    public string Direccion { get; set; } = string.Empty;
    public DateTime FechaEntrega { get; set; } = DateTime.Today;
    public string HorarioEntrega { get; set; } = "Mañana (8:00 a. m. - 12:00 m.)";
    public string Notas { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Total => Cantidad * PrecioUnitario;
    public DateTime Fecha { get; set; } = DateTime.Now;

    public string ResumenTotal => $"Total: L {Total:F2} ({Cantidad} u.) • Entrega: {FechaEntrega:dd/MM/yyyy}";
    public string ResumenCliente => $"{NombreCliente} • {ModalidadEntrega} ({HorarioEntrega})";
}