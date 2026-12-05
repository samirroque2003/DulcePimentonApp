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
}