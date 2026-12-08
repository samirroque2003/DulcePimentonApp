namespace DulcePimentonApp.Views;

public partial class CatalogoPage : ContentPage
{
    public CatalogoPage()
    {
        InitializeComponent();
    }

    private async void OnIrAPedidoClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//PedidoPage");
    }

    private async void OnPaginaOficialClicked(object? sender, EventArgs e)
    {
        try
        {
            await Launcher.Default.OpenAsync("https://dulce-pimenton-uth.web.app");
        }
        catch
        {
            await DisplayAlert("No se pudo abrir", "No fue posible abrir la página oficial. Comprueba tu conexión a Internet.", "OK");
        }
    }
}