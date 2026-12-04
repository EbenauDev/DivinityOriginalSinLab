namespace DivinityOriginalSin.WepApi.Core;

public class Resultado<TSucesso, TFalha>
{
    private Resultado(TSucesso sucesso, TFalha falha, bool ehSucesso)
    {
        Sucesso = sucesso;
        Falha = falha;
        EhSucesso = ehSucesso;
    }

    public TSucesso? Sucesso { get; private set; }
    public TFalha? Falha { get; private set; }
    public bool EhSucesso { get; private set; }
    public bool EhFalha => !EhSucesso;

    public static implicit operator Resultado<TSucesso, TFalha>(TSucesso sucesso)
    {
        return new Resultado<TSucesso, TFalha>(sucesso, default!, true);
    }

    public static implicit operator Resultado<TSucesso, TFalha>(TFalha falha)
    {
        return new Resultado<TSucesso, TFalha>(default!, falha, false);
    }
}
