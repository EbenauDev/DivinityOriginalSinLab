using DivinityOriginalSin.WepApi.Core;

namespace DivinityOriginalSin.WepApi.Dominio.Entidades;

public class LivroHabilidade : Item
{
    public LivroHabilidade(string titulo,
        string descricao,
        int valor,
        int nivel,
        int nivelExigido,
        int escolaId)
        : base(titulo, descricao, valor)
    {
        Nivel = nivel;
        NivelExigido = nivelExigido;
        EscolaId = escolaId;
    }

    public int Nivel { get; set; }

    public int NivelExigido { get; set; }

    public int EscolaId { get; set; }

    public Escola? Escola { get; set; }

    public static LivroHabilidade Nova(string titulo, string descricao, int valor, int nivel, int nivelExigido, int escolaId)
    {
        return new LivroHabilidade(titulo, descricao, valor, nivel, nivelExigido, escolaId);
    }

    public LivroHabilidade Atualizar(string titulo, string descricao, int valor, int nivel, int nivelExigido, int escolaId)
    {
        Titulo = titulo;
        Descricao = descricao;
        Valor = valor;
        Nivel = nivel;
        NivelExigido = nivelExigido;
        EscolaId = escolaId;
        return this;
    }

    public LivroHabilidade Excluir()
    {
        Excluido = true;
        return this;
    }
}
