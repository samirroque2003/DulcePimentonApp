using DulcePimentonApp.Services;

namespace DulcePimentonApp.Views;

public partial class HistorialPedidosPage : ContentPage
{
    public HistorialPedidosPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ListaPedidos.ItemsSource = PedidoLocalService.ObtenerPedidos();
    }

    private async void OnLimpiarClicked(object? sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert("Confirmar", "¿Borrar todos los pedidos guardados?", "Sí", "No");
        if (confirmar)
        {
            PedidoLocalService.LimpiarPedidos();
            ListaPedidos.ItemsSource = PedidoLocalService.ObtenerPedidos();
        }
    }

    private async void OnCancelarPedidoClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not string codigoOrden)
        {
            return;
        }

        bool confirmar = await DisplayAlert(
            "Cancelar pedido",
            $"¿Deseas cancelar el pedido {codigoOrden}? Se conservará en el historial.",
            "Sí, cancelar",
            "No");

        if (confirmar && PedidoLocalService.CancelarPedido(codigoOrden))
        {
            ListaPedidos.ItemsSource = PedidoLocalService.ObtenerPedidos();
        }
    }
}