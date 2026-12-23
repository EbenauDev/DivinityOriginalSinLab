using DivinityOriginalSin.WepApi.Core;

namespace DivinityOriginalSin.WepApi.Dominio.Entidades
{
    public class Imagem : Entity
    {
        public byte[] Dados { get; set; } = [];
        public string ContentType { get; set; } = "image/png";

        public Imagem Atualizar(byte[] dados, string contentType)
        {
            Dados = dados;
            ContentType = contentType;
            return this;
        }

        public static Imagem Nova(byte[] dados, string contentType)
        {
            return new Imagem
            {
                Dados = dados,
                ContentType = contentType
            };
        }
    }
}
