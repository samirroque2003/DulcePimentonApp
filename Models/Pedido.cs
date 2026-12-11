namespace DulcePimentonApp.Models;

public class Pedido
{
    public string CodigoOrden { get; set; } = string.Empty;
    public string Estado { get; set; } = "PENDIENTE";
    public bool Sincronizado { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string ModalidadEntrega { get; set; } = "Retiro en stand (Feria UTH Juticalpa)";
    public string Direccion { get; set; } = string.Empty;
    public DateTime FechaEntrega { get; set; } = DateTime.Today;
    public string HorarioEntrega { get; set; } = "Mañana (8:00 a. m. - 12:00 m.)";
    public string Notas { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal CostoEnvio { get; set; }
    public bool Cancelado { get; set; }
    public decimal Total => Cantidad * PrecioUnitario + CostoEnvio;
    public bool PuedeCancelarse => !Cancelado && Estado is not "CANCELADO" and not "RECIBIDO";
    public string EstadoResumen => Cancelado || Estado == "CANCELADO"
        ? "Estado: Cancelado"
        : Estado switch
        {
            "PREPARANDO" => "Estado: En preparación",
            "RECIBIDO" => "Estado: Entregado",
            _ => Sincronizado ? "Estado: Pendiente" : "Estado: Pendiente de sincronización"
        };
    public DateTime Fecha { get; set; } = DateTime.Now;

    public string ResumenTotal => CostoEnvio > 0
        ? $"Productos: L {Cantidad * PrecioUnitario:F2} • Envío: L {CostoEnvio:F2} • Total: L {Total:F2} • Entrega: {FechaEntrega:dd/MM/yyyy}"
        : $"Total: L {Total:F2} ({Cantidad} u.) • Entrega: {FechaEntrega:dd/MM/yyyy}";
    public string ResumenCliente => $"{NombreCliente} • {ModalidadEntrega} ({HorarioEntrega})";
}