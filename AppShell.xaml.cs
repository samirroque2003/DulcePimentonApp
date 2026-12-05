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
    }
}
