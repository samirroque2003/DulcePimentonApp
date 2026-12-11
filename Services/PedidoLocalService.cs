using System.Text.Json;
using System.Security.Cryptography;
using DulcePimentonApp.Models;

namespace DulcePimentonApp.Services;

public static class PedidoLocalService
{
    private const string StorageKey = "dulce_pimenton_pedidos_v1";
    private const string TokenStoragePrefix = "dulce_pimenton_token_";

    public static List<Pedido> ObtenerPedidos()
    {
        string json = Preferences.Get(StorageKey, "[]");
        return JsonSerializer.Deserialize<List<Pedido>>(json) ?? new List<Pedido>();
    }

    public static void GuardarPedido(Pedido nuevoPedido)
    {
        var lista = ObtenerPedidos();
        if (string.IsNullOrWhiteSpace(nuevoPedido.CodigoOrden))
        {
            nuevoPedido.CodigoOrden = GenerarCodigoPedido();
        }
        lista.Insert(0, nuevoPedido);
        Preferences.Set(StorageKey, JsonSerializer.Serialize(lista));
    }

    public static void ActualizarPedido(Pedido pedido, string? codigoAnterior = null)
    {
        var lista = ObtenerPedidos();
        var indice = lista.FindIndex(item => item.CodigoOrden == pedido.CodigoOrden ||
            (!string.IsNullOrWhiteSpace(codigoAnterior) && item.CodigoOrden == codigoAnterior));
        if (indice >= 0)
        {
            lista[indice] = pedido;
        }
        else
        {
            lista.Insert(0, pedido);
        }

        Preferences.Set(StorageKey, JsonSerializer.Serialize(lista));
    }

    public static async Task GuardarTokenAccesoAsync(string codigoPedido, string token)
    {
        await SecureStorage.Default.SetAsync(TokenStoragePrefix + codigoPedido, token);
    }

    public static Task<string?> ObtenerTokenAccesoAsync(string codigoPedido) =>
        SecureStorage.Default.GetAsync(TokenStoragePrefix + codigoPedido);

    public static async Task LimpiarPedidosAsync()
    {
        foreach (var pedido in ObtenerPedidos())
        {
            SecureStorage.Default.Remove(TokenStoragePrefix + pedido.CodigoOrden);
        }

        Preferences.Remove(StorageKey);
        await Task.CompletedTask;
    }

    public static bool CancelarPedido(string codigoOrden)
    {
        var lista = ObtenerPedidos();
        var pedido = lista.FirstOrDefault(p => p.CodigoOrden == codigoOrden);

        if (pedido is null || pedido.Cancelado)
        {
            return false;
        }

        pedido.Cancelado = true;
        pedido.Estado = "CANCELADO";
        Preferences.Set(StorageKey, JsonSerializer.Serialize(lista));
        return true;
    }

    public static void LimpiarPedidos()
    {
        Preferences.Remove(StorageKey);
    }

    private static string GenerarCodigoPedido() =>
        $"DP-{Convert.ToHexString(RandomNumberGenerator.GetBytes(12))}";
}