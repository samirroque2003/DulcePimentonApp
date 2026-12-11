using System.Text.RegularExpressions;
using DulcePimentonApp.Services;

namespace DulcePimentonApp.Views;

public partial class HistorialPedidosPage : ContentPage
{
    private bool _paginaActiva;
    private bool _sincronizacionEnCurso;

    public HistorialPedidosPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _paginaActiva = true;
        Dispatcher.StartTimer(TimeSpan.FromSeconds(30), () =>
        {
            if (!_paginaActiva)
            {
                return false;
            }

            _ = SincronizarEstadosAsync();
            return true;
        });
        ListaPedidos.ItemsSource = PedidoLocalService.ObtenerPedidos();
        await SincronizarEstadosAsync();
    }

    protected override void OnDisappearing()
    {
        _paginaActiva = false;
        base.OnDisappearing();
    }

    private async Task SincronizarEstadosAsync()
    {
        if (_sincronizacionEnCurso)
        {
            return;
        }

        _sincronizacionEnCurso = true;
        try
        {
            var pedidos = PedidoLocalService.ObtenerPedidos();
            bool huboCambios = false;
            foreach (var pedido in pedidos.Where(pedido => pedido.Sincronizado && pedido.Estado is "PENDIENTE" or "PREPARANDO"))
            {
                if (!_paginaActiva)
                {
                    break;
                }

                string? token;
                try
                {
                    token = await PedidoLocalService.ObtenerTokenAccesoAsync(pedido.CodigoOrden);
                }
                catch
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(token))
                {
                    continue;
                }

                var pedidoRemoto = await PedidoApiService.ConsultarPedidoAsync(pedido.CodigoOrden, token);
                if (pedidoRemoto is null || pedido.Estado == pedidoRemoto.Estado)
                {
                    continue;
                }

                pedido.Estado = pedidoRemoto.Estado;
                pedido.Cancelado = pedidoRemoto.Estado == "CANCELADO";
                PedidoLocalService.ActualizarPedido(pedido);
                huboCambios = true;
            }

            if (huboCambios && _paginaActiva)
            {
                ListaPedidos.ItemsSource = PedidoLocalService.ObtenerPedidos();
            }
        }
        finally
        {
            _sincronizacionEnCurso = false;
        }
    }

    private async void OnLimpiarClicked(object? sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert("Confirmar", "¿Borrar todos los pedidos guardados?", "Sí", "No");
        if (confirmar)
        {
            await PedidoLocalService.LimpiarPedidosAsync();
            ListaPedidos.ItemsSource = PedidoLocalService.ObtenerPedidos();
        }
    }

    private async void OnConsultarPedidoClicked(object? sender, EventArgs e)
    {
        string codigo = TxtCodigoPedido.Text?.Trim().ToUpperInvariant() ?? string.Empty;
        string token = TxtTokenAcceso.Text?.Trim() ?? string.Empty;
        if (!Regex.IsMatch(codigo, "^DP-[A-F0-9]{24}$") || !Regex.IsMatch(token, "^[A-Za-z0-9_-]{43}$"))
        {
            await DisplayAlert("Credenciales inválidas", "Introduce un código DP válido y el token privado de 43 caracteres.", "OK");
            return;
        }

        var pedido = await PedidoApiService.ConsultarPedidoAsync(codigo, token);
        if (pedido is null)
        {
            await DisplayAlert("Pedido no encontrado", "No se pudo validar el código y token. Comprueba los datos y la conexión.", "OK");
            return;
        }

        try
        {
            await PedidoLocalService.GuardarTokenAccesoAsync(pedido.CodigoOrden, token);
        }
        catch
        {
            await DisplayAlert("No se pudo guardar el acceso", $"Guarda este token en un lugar seguro para volver a abrir el pedido:\n\n{token}", "OK");
            return;
        }

        pedido.Sincronizado = true;
        PedidoLocalService.ActualizarPedido(pedido);
        ListaPedidos.ItemsSource = PedidoLocalService.ObtenerPedidos();
        TxtCodigoPedido.Text = string.Empty;
        TxtTokenAcceso.Text = string.Empty;
        await DisplayAlert("Pedido vinculado", $"El pedido {pedido.CodigoOrden} se añadió al historial de este dispositivo.", "OK");
    }

    private async void OnMostrarCredencialesClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not string codigo)
        {
            return;
        }

        try
        {
            string? token = await PedidoLocalService.ObtenerTokenAccesoAsync(codigo);
            if (!string.IsNullOrWhiteSpace(token))
            {
                await DisplayAlert("Acceso privado del pedido", $"Código: {codigo}\n\nToken privado: {token}\n\nGuarda ambos para consultar el pedido en otro dispositivo.", "OK");
                return;
            }
        }
        catch
        {
        }

        await DisplayAlert("Token no disponible", "No se encontró el token guardado. Necesitarás el token original para vincular este pedido en otro dispositivo.", "OK");
    }

    private async void OnCancelarPedidoClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not string codigo)
        {
            return;
        }

        bool confirmar = await DisplayAlert(
            "Cancelar pedido",
            $"¿Deseas cancelar el pedido {codigo}?",
            "Sí, cancelar",
            "No");
        if (!confirmar)
        {
            return;
        }

        var pedido = PedidoLocalService.ObtenerPedidos().FirstOrDefault(item => item.CodigoOrden == codigo);
        if (pedido is null)
        {
            return;
        }

        if (pedido.Sincronizado)
        {
            string? token;
            try
            {
                token = await PedidoLocalService.ObtenerTokenAccesoAsync(codigo);
            }
            catch
            {
                token = null;
            }

            if (string.IsNullOrWhiteSpace(token) || !await PedidoApiService.CancelarPedidoAsync(codigo, token))
            {
                await DisplayAlert("No se pudo cancelar", "No se pudo validar el pedido con el servidor. Comprueba tu conexión e inténtalo de nuevo.", "OK");
                return;
            }
        }

        if (PedidoLocalService.CancelarPedido(codigo))
        {
            ListaPedidos.ItemsSource = PedidoLocalService.ObtenerPedidos();
            var mensaje = pedido.Sincronizado
                ? "El pedido se canceló en el servidor."
                : "El pedido se canceló solo en este dispositivo porque aún no se había sincronizado.";
            await DisplayAlert("Pedido cancelado", mensaje, "OK");
        }
    }
}