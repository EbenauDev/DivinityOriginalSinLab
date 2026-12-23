namespace DivinityOriginalSin.WepApi.Aplicacao.Models
{
    public class NovoPersonagemModel
    {
        public byte[] Imagem { get; set; }
        public string ImagemContentType { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public int Valor { get; set; }
        public int Atitude { get; set; }
        public int Nivel { get; set; }
    }
}
