using DivinityOriginalSin.WepApi.Dominio.Entidades;

namespace DivinityOriginalSin.WepApi.Aplicacao.Models
{
    public class PocaoModel
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public int Valor { get; set; }
        public decimal Peso { get; set; }
        public ETipoPocao Tipo { get; set; }
    }
}
