using DivinityOriginalSin.WepApi.Core;

namespace DivinityOriginalSin.WepApi.Dominio.Entidades;

public enum ETipoTransacao
{
    Compra = 1,
    Venda = 2,
    Troca = 3,
    Furto = 4,
    Largar = 5,
}

public class InventarioTransacao : Entity
{
    public InventarioTransacaoItem TransacaoOrigem { get; set; }
    public InventarioTransacaoItem InventarioDestino { get; set; }
    public ETipoTransacao Tipo { get; set; }
}


public class InventarioTransacaoItem
{
    public int InventarioId { get; set; }
    public IEnumerable<Item> ItensTransacao { get; set; }
    public int Valor { get; set; }
}
