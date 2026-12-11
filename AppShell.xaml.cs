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