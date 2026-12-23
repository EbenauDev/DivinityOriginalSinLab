using DivinityOriginalSin.WepApi.Core;

namespace DivinityOriginalSin.WepApi.Dominio.Entidades;

public class Inventario : Entity
{
    private readonly List<InventarioItem> _itens = new List<InventarioItem>();

    public Inventario() { }

    public Inventario(int personagemId)
    {
        PersonagemId = personagemId;
    }

    public int PersonagemId { get; private set; }

    public IReadOnlyCollection<InventarioItem> Itens => _itens.AsReadOnly();

    public void AdicionarItem(Item item, int quantidade)
    {
        _itens.Add(new InventarioItem(item, quantidade, Id));
    }

    public void RemoverItem(int itemId)
    {
        var inventarioItem = _itens.FirstOrDefault(i => i.ItemId== itemId);
        if (inventarioItem != null)
        {
            _itens.Remove(inventarioItem);
        }
    }

}


public class InventarioItem : Entity
{
    private InventarioItem() { }

    public InventarioItem(Item item, int quantidade, int inventarioId)
    {
        Item = item;
        Quantidade = quantidade;
        InventarioId = inventarioId;
    }

    public Item Item { get; set; }

    public int ItemId { get; private set; }
    public int Quantidade { get; set; }
    public int InventarioId { get; set; }

}
