using DulcePimentonApp.Views;

namespace DulcePimentonApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(PedidoPage), typeof(PedidoPage));
        }

        // Si la app se abrio desde la pagina web, manda directo a la pestana de Pedir
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (Preferences.Get("web_pendiente", false))
            {
                await GoToAsync("//PedidoPage");
            }
        }
    }
}
