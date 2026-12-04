namespace DivinityOriginalSin.WepApi.Dominio.Entidades
{
    public class PergaminhoHabilidade : Item
    {
        public PergaminhoHabilidade(string titulo, string descricao, int valor, int nivelExigido, int escolaId)
            : base(titulo, descricao, valor)
        {
            NivelExigido = nivelExigido;
            EscolaId = escolaId;
        }

        public int NivelExigido { get; set; }

        public int EscolaId { get; set; }

        public Escola? Escola { get; set; }

        public static PergaminhoHabilidade Nova(string titulo, string descricao, int valor, int nivelExigido, int escolaId)
        {
            return new PergaminhoHabilidade(titulo, descricao, valor, nivelExigido, escolaId);
        }

        public PergaminhoHabilidade Atualizar(string titulo, string descricao, int valor, int nivelExigido, int escolaId)
        {
            Titulo = titulo;
            Descricao = descricao;
            Valor = valor;
            NivelExigido = nivelExigido;
            EscolaId = escolaId;
            return this;
        }

        public PergaminhoHabilidade Excluir()
        {
            Excluido = true;
            return this;
        }
    }
}
