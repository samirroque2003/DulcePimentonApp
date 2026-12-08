using System.Text.Json;
using DulcePimentonApp.Models;

namespace DulcePimentonApp.Services;

public static class PedidoLocalService
{
    private const string StorageKey = "dulce_pimenton_pedidos_v1";

    public static List<Pedido> ObtenerPedidos()
    {
        string json = Preferences.Get(StorageKey, "[]");
        return JsonSerializer.Deserialize<List<Pedido>>(json) ?? new List<Pedido>();
    }

    public static void GuardarPedido(Pedido nuevoPedido)
    {
        var lista = ObtenerPedidos();
        nuevoPedido.CodigoOrden = $"DP-{lista.Count + 1:D3}";
        lista.Insert(0, nuevoPedido);
        Preferences.Set(StorageKey, JsonSerializer.Serialize(lista));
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
        Preferences.Set(StorageKey, JsonSerializer.Serialize(lista));
        return true;
    }

    public static void LimpiarPedidos()
    {
        Preferences.Remove(StorageKey);
    }
}