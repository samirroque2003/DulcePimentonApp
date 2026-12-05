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
}