using System.Globalization;
using System.Text;

namespace DulcePimentonApp.Views;

public partial class AsistenteIAPage : ContentPage
{
    public AsistenteIAPage()
    {
        InitializeComponent();
    }

    private async void OnPreguntaRapidaClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            TxtConsulta.Text = btn.Text;
            await ResponderConsultaAsync(btn.Text);
        }
    }

    private async void OnConsultarClicked(object? sender, EventArgs e)
    {
        string texto = TxtConsulta.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(texto))
        {
            LblRespuesta.Text = "Por favor escribe una pregunta para poder ayudarte.";
            return;
        }
        await ResponderConsultaAsync(texto);
    }

    private void OnLimpiarClicked(object? sender, EventArgs e)
    {
        TxtConsulta.Text = string.Empty;
        LblRespuesta.Text = "¡Hola! Soy tu ayudante de Dulce Pimentón. Elige una pregunta rápida o cuéntame qué quieres saber.";
        TxtConsulta.Focus();
    }

    private async Task ResponderConsultaAsync(string consulta)
    {
        IndicadorRespuesta.IsVisible = true;
        IndicadorRespuesta.IsRunning = true;
        await Task.Delay(180);

        string q = Normalizar(consulta);

        if (q.Contains("pica") || q.Contains("picante") || q.Contains("sabor") || q.Contains("chile"))
        {
            LblRespuesta.Text = "No es picante. Aunque lleva pimentón rojo y un toque sutil de chile en hojuelas, su sabor es agradablemente dulce y contrasta muy bien con el queso crema.";
        }
        else if (q.Contains("conserv") || q.Contains("dura") || q.Contains("refri") || q.Contains("tiempo") || q.Contains("caduc"))
        {
            LblRespuesta.Text = "Debe mantenerse bien tapado en refrigeración a 4 °C. Su vida útil estimada es de 15 días; la galleta salada se conserva en un lugar seco.";
        }
        else if (q.Contains("alerg") || q.Contains("lact") || q.Contains("gluten") || q.Contains("ingred") || q.Contains("lleva"))
        {
            LblRespuesta.Text = "Ingredientes: pimentón rojo, azúcar, vinagre blanco, agua purificada y chile en hojuelas. Alérgenos: contiene lácteos (queso crema) y trigo/gluten (galleta salada).";
        }
        else if (q.Contains("precio") || q.Contains("cuesta") || q.Contains("vale") || q.Contains("cuanto"))
        {
            LblRespuesta.Text = "El precio de presentación en feria es de L 60.00 e incluye envase dividido con mermelada, queso crema y un paquete individual de galleta salada.";
        }
        else if (q.Contains("que es") || q.Contains("producto") || q.Contains("presentacion"))
        {
            LblRespuesta.Text = "Dulce Pimentón es una mermelada artesanal de pimentón rojo acompañada de queso crema y galleta salada: una combinación dulce, cremosa y con un toque especial.";
        }
        else
        {
            LblRespuesta.Text = "Todavía no tengo esa respuesta, pero sí puedo ayudarte con sabor, ingredientes, alérgenos, conservación, presentación y precio. También puedes hablar con un encargado del stand.";
        }

        IndicadorRespuesta.IsRunning = false;
        IndicadorRespuesta.IsVisible = false;
    }

    private static string Normalizar(string texto)
    {
        string normalizado = texto.Normalize(NormalizationForm.FormD);
        StringBuilder resultado = new();

        foreach (char caracter in normalizado)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(caracter) != UnicodeCategory.NonSpacingMark)
            {
                resultado.Append(char.ToLowerInvariant(caracter));
            }
        }

        return resultado.ToString().Normalize(NormalizationForm.FormC);
    }

    private async void OnDerivacionHumanaClicked(object? sender, EventArgs e)
    {
        await DisplayAlert(
            "Derivación humana",
            "Acércate al stand de Dulce Pimentón o solicita atención del equipo de Mercadotecnia I para consultas personalizadas o pedidos por mayor.",
            "Entendido");
    }
}