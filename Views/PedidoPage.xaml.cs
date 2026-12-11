using System.Globalization;
using DulcePimentonApp.Models;
using DulcePimentonApp.Services;

namespace DulcePimentonApp.Views;

public partial class PedidoPage : ContentPage
{
    private const decimal PrecioUnitario = 30.00m;
    private const decimal CostoEnvioJuticalpa = 60.00m;
    private const decimal CostoEnvioSanFranciscoPaz = 100.00m;
    private const string WhatsAppNegocio = "50499945956";

    public PedidoPage()
    {
        InitializeComponent();
        PickerEntrega.SelectedIndex = 0;
        PickerHorario.SelectedIndex = 0;
        PickerFecha.MinimumDate = DateTime.Today;
        PickerFecha.Date = DateTime.Today;
        ActualizarTotal();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarPedidoDesdeWeb();
    }

    // Rellena los campos automaticamente cuando el cliente llega desde la pagina web
    public void CargarPedidoDesdeWeb()
    {
        if (!Preferences.Get("web_pendiente", false))
        {
            return;
        }

        string nombre = Preferences.Get("web_nombre", string.Empty);
        string telefono = Preferences.Get("web_telefono", string.Empty);
        string entrega = Preferences.Get("web_entrega", string.Empty);
        string direccion = Preferences.Get("web_direccion", string.Empty);
        string fechaTxt = Preferences.Get("web_fecha", string.Empty);
        string horario = Preferences.Get("web_horario", string.Empty);
        string cantidadTxt = Preferences.Get("web_cantidad", "1");
        string notas = Preferences.Get("web_notas", string.Empty);

        if (!string.IsNullOrWhiteSpace(nombre)) TxtNombre.Text = nombre;
        if (!string.IsNullOrWhiteSpace(telefono))
        {
            TxtTelefono.Text = telefono.Length > 8 ? telefono[..8] : telefono;
        }

        if (entrega.Contains("San Francisco", StringComparison.OrdinalIgnoreCase))
        {
            PickerEntrega.SelectedIndex = 2;
        }
        else if (entrega.Contains("Juticalpa", StringComparison.OrdinalIgnoreCase) &&
                 entrega.Contains("domicilio", StringComparison.OrdinalIgnoreCase))
        {
            PickerEntrega.SelectedIndex = 1;
        }
        else
        {
            PickerEntrega.SelectedIndex = 0;
        }

        PanelDireccion.IsVisible = PickerEntrega.SelectedIndex > 0;
        if (!string.IsNullOrWhiteSpace(direccion)) TxtDireccion.Text = direccion;

        if (DateTime.TryParseExact(fechaTxt, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaWeb) &&
            fechaWeb >= DateTime.Today)
        {
            PickerFecha.Date = fechaWeb;
        }

        PickerHorario.SelectedIndex = horario.Contains("Tarde", StringComparison.OrdinalIgnoreCase) ? 1 : 0;

        if (int.TryParse(cantidadTxt, out int cant))
        {
            cant = Math.Clamp(cant, 1, 20);
            StepperCantidad.Value = cant;
            LblCantidad.Text = cant == 1 ? "1 unidad" : $"{cant} unidades";
        }

        if (!string.IsNullOrWhiteSpace(notas)) TxtNotas.Text = notas;

        ActualizarTotal();
        Preferences.Set("web_pendiente", false);
    }

    private void OnModalidadCambiada(object? sender, EventArgs e)
    {
        PanelDireccion.IsVisible = PickerEntrega.SelectedIndex > 0;
        ActualizarTotal();
    }

    private void OnCantidadCambiada(object? sender, ValueChangedEventArgs e)
    {
        int cantidad = (int)e.NewValue;
        LblCantidad.Text = cantidad == 1 ? "1 unidad" : $"{cantidad} unidades";
        ActualizarTotal();
    }

    private void ActualizarTotal()
    {
        decimal subtotal = (decimal)StepperCantidad.Value * PrecioUnitario;
        decimal envio = CostoEnvioSeleccionado;
        LblTotal.Text = $"Productos: L {subtotal:F2} + envío: L {envio:F2} = L {subtotal + envio:F2}";
    }

    private decimal CostoEnvioSeleccionado => PickerEntrega.SelectedIndex switch
    {
        1 => CostoEnvioJuticalpa,
        2 => CostoEnvioSanFranciscoPaz,
        _ => 0m
    };

    private async void OnConfirmarPedidoClicked(object? sender, EventArgs e)
    {
        string nombre = TxtNombre.Text?.Trim() ?? string.Empty;
        string telefono = TxtTelefono.Text?.Trim() ?? string.Empty;
        bool esDomicilio = PickerEntrega.SelectedIndex > 0;
        string direccion = TxtDireccion.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(nombre))
        {
            await DisplayAlert("Falta tu nombre", "Ingresa tu nombre para apartar el encargo.", "OK");
            return;
        }

        if (telefono.Length != 8 || !telefono.All(char.IsDigit))
        {
            await DisplayAlert("Teléfono inválido", "Ingresa un número de 8 dígitos.", "OK");
            return;
        }

        if (esDomicilio && string.IsNullOrWhiteSpace(direccion))
        {
            await DisplayAlert("Falta dirección", "Indica tu barrio o punto de referencia para la entrega.", "OK");
            return;
        }

        var pedido = new Pedido
        {
            NombreCliente = nombre,
            Telefono = telefono,
            ModalidadEntrega = PickerEntrega.SelectedItem?.ToString() ?? "Retiro en stand (Feria UTH Juticalpa)",
            Direccion = esDomicilio ? direccion : "Stand UTH",
            FechaEntrega = PickerFecha.Date ?? DateTime.Today,
            HorarioEntrega = PickerHorario.SelectedItem?.ToString() ?? "Mañana",
            Notas = TxtNotas.Text?.Trim() ?? string.Empty,
            Cantidad = (int)StepperCantidad.Value,
            PrecioUnitario = PrecioUnitario,
            CostoEnvio = CostoEnvioSeleccionado
        };

        PedidoLocalService.GuardarPedido(pedido);
        string codigoLocal = pedido.CodigoOrden;
        var credenciales = await PedidoApiService.EnviarPedidoAsync(pedido);
        bool sincronizado = credenciales is not null;
        if (credenciales is not null)
        {
            pedido.CodigoOrden = credenciales.CodigoPedido;
            pedido.Sincronizado = true;
            pedido.Estado = "PENDIENTE";
            try
            {
                await PedidoLocalService.GuardarTokenAccesoAsync(pedido.CodigoOrden, credenciales.TokenAcceso);
            }
            catch
            {
            }

            PedidoLocalService.ActualizarPedido(pedido, codigoLocal);
        }

        string estadoApi = sincronizado
            ? $"Pedido enviado al panel administrador. Guarda el token para consultarlo desde otros dispositivos.\n\nCódigo de pedido: {pedido.CodigoOrden}\nToken privado: {credenciales!.TokenAcceso}"
            : "No se pudo enviar al panel administrador; quedó guardado solo en este dispositivo. Para consultarlo desde otros dispositivos, necesitará conexión y sincronización.";

        bool enviarWhatsApp = await DisplayAlert(
            "¡Encargo confirmado!",
            $"Código: {pedido.CodigoOrden}\nEntrega: {pedido.FechaEntrega:dd/MM/yyyy} ({pedido.HorarioEntrega})\nProductos: L {pedido.Cantidad * pedido.PrecioUnitario:F2}\nEnvío: L {pedido.CostoEnvio:F2}\nTotal: L {pedido.Total:F2}\n\nTu encargo ya quedó guardado en 'Mis Pedidos'. {estadoApi}\n\n¿Deseas enviarlo también por WhatsApp?",
            "Enviar por WhatsApp",
            "No enviar WhatsApp");

        if (enviarWhatsApp)
        {
            string mensaje = Uri.EscapeDataString(
                $"Hola Dulce Pimentón, confirmo mi encargo {pedido.CodigoOrden}:\n" +
                $"• Cliente: {pedido.NombreCliente}\n" +
                $"• Cantidad: {pedido.Cantidad} u. (L {pedido.Cantidad * pedido.PrecioUnitario:F2})\n" +
                $"• Envío: L {pedido.CostoEnvio:F2}\n" +
                $"• Total: L {pedido.Total:F2}\n" +
                $"• Modalidad: {pedido.ModalidadEntrega}\n" +
                $"• Dirección: {pedido.Direccion}\n" +
                $"• Fecha: {pedido.FechaEntrega:dd/MM/yyyy} - {pedido.HorarioEntrega}");

            try
            {
                await Launcher.Default.OpenAsync($"https://wa.me/{WhatsAppNegocio}?text={mensaje}");
            }
            catch
            {
                await DisplayAlert("Sin WhatsApp", "Tu encargo sigue guardado en la app sin problema.", "OK");
            }
        }

        TxtNombre.Text = string.Empty;
        TxtTelefono.Text = string.Empty;
        TxtDireccion.Text = string.Empty;
        TxtNotas.Text = string.Empty;
        StepperCantidad.Value = 1;
        PickerEntrega.SelectedIndex = 0;
    }
}