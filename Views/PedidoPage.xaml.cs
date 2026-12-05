using DulcePimentonApp.Models;
using DulcePimentonApp.Services;

namespace DulcePimentonApp.Views;

public partial class PedidoPage : ContentPage
{
    private const decimal PrecioUnitario = 60.00m; // Ajustar al precio oficial de M I
    private const string WhatsAppNegocio = "50499945956";

    public PedidoPage()
    {
        InitializeComponent();
        PickerEntrega.SelectedIndex = 0;
        PickerHorario.SelectedIndex = 0;
        PickerFecha.MinimumDate = DateTime.Today;
        PickerFecha.Date = DateTime.Today;
    }

    private void OnModalidadCambiada(object? sender, EventArgs e)
    {
        PanelDireccion.IsVisible = PickerEntrega.SelectedIndex == 1;
    }

    private void OnCantidadCambiada(object? sender, ValueChangedEventArgs e)
    {
        int cantidad = (int)e.NewValue;
        LblCantidad.Text = cantidad == 1 ? "1 unidad" : $"{cantidad} unidades";
        LblTotal.Text = $"Total a pagar al recibir: L {cantidad * PrecioUnitario:F2}";
    }

    private async void OnConfirmarPedidoClicked(object? sender, EventArgs e)
    {
        string nombre = TxtNombre.Text?.Trim() ?? string.Empty;
        string telefono = TxtTelefono.Text?.Trim() ?? string.Empty;
        bool esDomicilio = PickerEntrega.SelectedIndex == 1;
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
            ModalidadEntrega = PickerEntrega.SelectedItem?.ToString() ?? "Retiro en stand",
            Direccion = esDomicilio ? direccion : "Stand UTH",
            FechaEntrega = PickerFecha.Date ?? DateTime.Today,
            HorarioEntrega = PickerHorario.SelectedItem?.ToString() ?? "Mañana",
            Notas = TxtNotas.Text?.Trim() ?? string.Empty,
            Cantidad = (int)StepperCantidad.Value,
            PrecioUnitario = PrecioUnitario
        };

        PedidoLocalService.GuardarPedido(pedido);

        bool enviarWhatsApp = await DisplayAlert(
            "¡Encargo confirmado!",
            $"Código: {pedido.CodigoOrden}\nEntrega: {pedido.FechaEntrega:dd/MM/yyyy} ({pedido.HorarioEntrega})\nTotal: L {pedido.Total:F2}\n\nTu encargo ya quedó guardado en 'Mis Pedidos'. ¿Deseas enviarlo también por WhatsApp?",
            "Enviar por WhatsApp",
            "Solo guardar");

        if (enviarWhatsApp)
        {
            string mensaje = Uri.EscapeDataString(
                $"Hola Dulce Pimentón, confirmo mi encargo {pedido.CodigoOrden}:\n" +
                $"• Cliente: {pedido.NombreCliente}\n" +
                $"• Cantidad: {pedido.Cantidad} u. (L {pedido.Total:F2})\n" +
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