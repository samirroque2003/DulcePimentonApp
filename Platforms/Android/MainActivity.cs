using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using DulcePimentonApp.Views;

namespace DulcePimentonApp
{
    // Registra el esquema dulcepimenton://pedido para abrir la app directo desde la pagina web
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    [IntentFilter(
        new[] { Intent.ActionView },
        Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
        DataScheme = "dulcepimenton",
        DataHost = "pedido")]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            ProcesarEnlaceWeb(Intent, appYaAbierta: false);
        }

        // Se ejecuta si la app ya estaba abierta en segundo plano y el usuario viene desde la web
        protected override void OnNewIntent(Intent? intent)
        {
            base.OnNewIntent(intent);
            Intent = intent;
            ProcesarEnlaceWeb(intent, appYaAbierta: true);
        }

        private void ProcesarEnlaceWeb(Intent? intent, bool appYaAbierta)
        {
            var uri = intent?.Data;
            if (uri is null || !string.Equals(uri.Scheme, "dulcepimenton", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // Guarda los parametros que envio la pagina web para cargarlos en PedidoPage
            Preferences.Set("web_nombre", uri.GetQueryParameter("nombre") ?? string.Empty);
            Preferences.Set("web_telefono", uri.GetQueryParameter("telefono") ?? string.Empty);
            Preferences.Set("web_entrega", uri.GetQueryParameter("entrega") ?? string.Empty);
            Preferences.Set("web_direccion", uri.GetQueryParameter("direccion") ?? string.Empty);
            Preferences.Set("web_fecha", uri.GetQueryParameter("fecha") ?? string.Empty);
            Preferences.Set("web_horario", uri.GetQueryParameter("horario") ?? string.Empty);
            Preferences.Set("web_cantidad", uri.GetQueryParameter("cantidad") ?? "1");
            Preferences.Set("web_notas", uri.GetQueryParameter("notas") ?? string.Empty);
            Preferences.Set("web_pendiente", true);

            if (appYaAbierta)
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    if (Shell.Current is null) return;
                    await Shell.Current.GoToAsync("//PedidoPage");

                    // Si ya estaba en la pestana Pedir, recarga el formulario con los datos nuevos
                    if (Shell.Current.CurrentPage is PedidoPage paginaPedido)
                    {
                        paginaPedido.CargarPedidoDesdeWeb();
                    }
                });
            }
        }
    }
}
