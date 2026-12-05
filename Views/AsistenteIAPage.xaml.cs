namespace DulcePimentonApp.Views;

public partial class AsistenteIAPage : ContentPage
{
    public AsistenteIAPage()
    {
        InitializeComponent();
    }

    private void OnPreguntaRapidaClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            ResponderConsulta(btn.Text);
        }
    }

    private void OnConsultarClicked(object? sender, EventArgs e)
    {
        string texto = TxtConsulta.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(texto))
        {
            LblRespuesta.Text = "Por favor escribe una pregunta para poder ayudarte.";
            return;
        }
        ResponderConsulta(texto);
    }

    private void ResponderConsulta(string consulta)
    {
        string q = consulta.ToLowerInvariant();

        if (q.Contains("pica") || q.Contains("picante") || q.Contains("sabor"))
        {
            LblRespuesta.Text = "No es picante. Aunque lleva pimentón rojo y un toque sutil de chile en hojuelas, su sabor es agradablemente dulce y hace contraste con el queso crema.";
        }
        else if (q.Contains("conserv") || q.Contains("dura") || q.Contains("refri") || q.Contains("tiempo"))
        {
            LblRespuesta.Text = "Debe mantenerse bien tapado en refrigeración a 4 °C. Su vida útil estimada es de 15 días y la galleta salada se conserva en lugar seco.";
        }
        else if (q.Contains("alerg") || q.Contains("lact") || q.Contains("gluten") || q.Contains("ingred"))
        {
            LblRespuesta.Text = "Ingredientes: pimentón rojo, azúcar, vinagre blanco, agua purificada y chile en hojuelas. Alérgenos: contiene lácteos (queso crema) y trigo/gluten (galleta salada).";
        }
        else if (q.Contains("precio") || q.Contains("cuesta") || q.Contains("vale"))
        {
            LblRespuesta.Text = "El precio de presentación en feria es de L 60.00 e incluye envase dividido con mermelada, queso crema y paquete individual de galleta salada.";
        }
        else
        {
            LblRespuesta.Text = "Esa consulta está fuera de mi base autorizada (solo respondo sobre sabor, ingredientes, alérgenos, conservación y precio). Usa el botón de abajo para hablar con un encargado del stand.";
        }
    }

    private async void OnDerivacionHumanaClicked(object? sender, EventArgs e)
    {
        await DisplayAlert(
            "Derivación humana",
            "Acércate al stand de Dulce Pimentón o solicita atención del equipo de Mercadotecnia I para consultas personalizadas o pedidos por mayor.",
            "Entendido");
    }
}