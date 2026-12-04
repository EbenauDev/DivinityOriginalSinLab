namespace DivinityOriginalSin.WepApi.Aplicacao.Models
{
    public class PergaminhoHabilidadeModel
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public int Valor { get; set; }
        public int NivelExigido { get; set; }
        public int EscolaId { get; set; }
    }
}
