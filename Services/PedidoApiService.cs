using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using DulcePimentonApp.Models;

namespace DulcePimentonApp.Services;

public sealed record CredencialesPedido(string CodigoPedido, string TokenAcceso);

public static class PedidoApiService
{
    private const string BaseUrl = "http://192.168.1.19:5243/";

    private static readonly HttpClient Cliente = new()
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    public static async Task<CredencialesPedido?> EnviarPedidoAsync(Pedido pedido)
    {
        var datos = new
        {
            cliente_nombre = pedido.NombreCliente,
            cliente_telefono = pedido.Telefono,
            detalle_pedido = "Producto: Dulce Pimentón\n" +
                             $"Cantidad: {pedido.Cantidad}\n" +
                             $"Precio unitario: L {pedido.PrecioUnitario:F2}\n" +
                             $"Entrega: {pedido.ModalidadEntrega}\n" +
                             $"Dirección: {pedido.Direccion}\n" +
                             $"Fecha de entrega: {pedido.FechaEntrega:yyyy-MM-dd}\n" +
                             $"Horario: {pedido.HorarioEntrega}\n" +
                             $"Notas: {pedido.Notas}",
            total = pedido.Total
        };

        try
        {
            using var respuesta = await Cliente.PostAsJsonAsync(
                new Uri(new Uri(BaseUrl), "api/pedidos"),
                datos);

            if (!respuesta.IsSuccessStatusCode)
            {
                return null;
            }

            var resultado = await respuesta.Content.ReadFromJsonAsync<RespuestaApi>();
            if (resultado is null ||
                !string.Equals(resultado.Status, "success", StringComparison.OrdinalIgnoreCase) ||
                string.IsNullOrWhiteSpace(resultado.CodigoPedido) ||
                string.IsNullOrWhiteSpace(resultado.TokenAcceso))
            {
                return null;
            }

            return new CredencialesPedido(resultado.CodigoPedido, resultado.TokenAcceso);
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static async Task<Pedido?> ConsultarPedidoAsync(string codigoPedido, string tokenAcceso)
    {
        try
        {
            using var respuesta = await Cliente.PostAsJsonAsync(
                new Uri(new Uri(BaseUrl), "api/pedidos/consultar"),
                new { codigo_pedido = codigoPedido, token_acceso = tokenAcceso });

            if (!respuesta.IsSuccessStatusCode)
            {
                return null;
            }

            using var documento = await respuesta.Content.ReadFromJsonAsync<JsonDocument>();
            if (documento is null)
            {
                return null;
            }

            var pedidoJson = ObtenerObjetoPedido(documento.RootElement);
            return pedidoJson.ValueKind == JsonValueKind.Object
                ? ConvertirPedido(pedidoJson, codigoPedido)
                : null;
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static async Task<bool> CancelarPedidoAsync(string codigoPedido, string tokenAcceso)
    {
        try
        {
            using var respuesta = await Cliente.PostAsJsonAsync(
                new Uri(new Uri(BaseUrl), "api/pedidos/cancelar"),
                new { codigo_pedido = codigoPedido, token_acceso = tokenAcceso });

            if (!respuesta.IsSuccessStatusCode)
            {
                return false;
            }

            using var documento = await respuesta.Content.ReadFromJsonAsync<JsonDocument>();
            return documento is not null &&
                   documento.RootElement.TryGetProperty("status", out var status) &&
                   string.Equals(status.GetString(), "success", StringComparison.OrdinalIgnoreCase) &&
                   documento.RootElement.TryGetProperty("estado", out var estado) &&
                   string.Equals(estado.GetString(), "CANCELADO", StringComparison.OrdinalIgnoreCase);
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch (TaskCanceledException)
        {
            return false;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static JsonElement ObtenerObjetoPedido(JsonElement respuesta)
    {
        if (respuesta.ValueKind == JsonValueKind.Array)
        {
            return respuesta.GetArrayLength() > 0 ? respuesta[0] : default;
        }

        if (respuesta.ValueKind != JsonValueKind.Object)
        {
            return default;
        }

        if (respuesta.TryGetProperty("pedido", out var pedido))
        {
            return pedido;
        }

        if (respuesta.TryGetProperty("data", out var data))
        {
            return ObtenerObjetoPedido(data);
        }

        return respuesta;
    }

    private static Pedido ConvertirPedido(JsonElement json, string codigoSolicitado)
    {
        var detalle = LeerTexto(json, "detalle_pedido");
        var cantidad = int.TryParse(LeerDetalle(detalle, "Cantidad"), out var cantidadLeida) ? cantidadLeida : 1;
        var precioUnitario = DecimalDetalle(detalle, "Precio unitario");
        var total = Decimal(json, "total");
        var estado = LeerTexto(json, "estado");
        var fechaEntrega = DateTime.TryParse(LeerDetalle(detalle, "Fecha de entrega"), out var fecha)
            ? fecha
            : DateTime.Today;

        return new Pedido
        {
            CodigoOrden = LeerTexto(json, "codigo_pedido") is { Length: > 0 } codigo ? codigo : codigoSolicitado,
            NombreCliente = LeerTexto(json, "cliente_nombre"),
            Telefono = LeerTexto(json, "cliente_telefono"),
            Cantidad = cantidad,
            PrecioUnitario = precioUnitario > 0 ? precioUnitario : cantidad > 0 ? total / cantidad : total,
            CostoEnvio = Math.Max(0, total - cantidad * precioUnitario),
            ModalidadEntrega = LeerDetalle(detalle, "Entrega"),
            Direccion = LeerDetalle(detalle, "Dirección"),
            FechaEntrega = fechaEntrega,
            HorarioEntrega = LeerDetalle(detalle, "Horario"),
            Notas = LeerDetalle(detalle, "Notas"),
            Estado = string.IsNullOrWhiteSpace(estado) ? "PENDIENTE" : estado,
            Sincronizado = true
        };
    }

    private static string LeerTexto(JsonElement json, string nombre) =>
        json.TryGetProperty(nombre, out var valor) && valor.ValueKind != JsonValueKind.Null
            ? valor.ToString()
            : string.Empty;

    private static decimal Decimal(JsonElement json, string nombre) =>
        json.TryGetProperty(nombre, out var valor) && decimal.TryParse(valor.ToString(), out var numero)
            ? numero
            : 0m;

    private static decimal DecimalDetalle(string detalle, string etiqueta) =>
        decimal.TryParse(LeerDetalle(detalle, etiqueta).Replace("L", string.Empty, StringComparison.OrdinalIgnoreCase).Trim(), out var numero)
            ? numero
            : 0m;

    private static string LeerDetalle(string detalle, string etiqueta) =>
        detalle.Split('\n').FirstOrDefault(linea => linea.StartsWith($"{etiqueta}: ", StringComparison.OrdinalIgnoreCase))?[ (etiqueta.Length + 2)..].Trim() ?? string.Empty;

    private sealed class RespuestaApi
    {
        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("codigo_pedido")]
        public string? CodigoPedido { get; set; }

        [JsonPropertyName("token_acceso")]
        public string? TokenAcceso { get; set; }
    }
}
