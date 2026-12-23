namespace DivinityOriginalSin.WepApi.Dominio.Entidades;

public enum ETipoPocao
{
    Cura = 1,
    Buff = 2,
    Debuff = 3
}

public class Pocao : Item
{
    public Pocao(
        string titulo,
        string descricao,
        int valor,
        decimal peso,
        ETipoPocao tipo)
        : base(titulo, descricao, valor)
    {
        Peso = peso;
        Tipo = tipo;
        TipoItem = ETipoItem.Pocao;
    }

    public decimal Peso { get; set; }
    public ETipoPocao Tipo { get; set; }

    public static Pocao Nova(string titulo, string descricao, int valor, decimal peso, ETipoPocao tipo)
    {
        return new Pocao(titulo, descricao, valor, peso, tipo);
    }

    public Pocao Atualizar(string titulo, string descricao, int valor, decimal peso, ETipoPocao tipo)
    {
        Titulo = titulo;
        Descricao = descricao;
        Valor = valor;
        Peso = peso;
        Tipo = tipo;
        return this;
    }
}
