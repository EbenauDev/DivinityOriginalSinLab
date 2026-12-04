namespace DivinityOriginalSin.WepApi.Core;

public class Falha
{
    public string Tipo { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;

    public Falha() { }

    public Falha(string tipo, string mensagem)
    {
        Tipo = tipo;
        Mensagem = mensagem;
    }

    public static Falha Nova(string tipo, string mensagem)
    {
        return new Falha(tipo, mensagem);
    }
}
