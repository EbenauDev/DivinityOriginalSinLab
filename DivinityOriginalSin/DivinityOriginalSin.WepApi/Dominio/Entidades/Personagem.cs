using DivinityOriginalSin.WepApi.Core;

namespace DivinityOriginalSin.WepApi.Dominio.Entidades
{
    public class Personagem : Entity
    {
        public Personagem(int? imagemId, string nome, string descricao, int valor, int atitude, int nivel, ENivelPrivilegio nivelPrivilegio)
        {
            ImagemId = imagemId;
            Nome = nome;
            Descricao = descricao;
            Valor = valor;
            Atitude = atitude;
            Nivel = nivel;
            NivelPrivilegio = nivelPrivilegio;
        }

        public int? ImagemId { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public int Valor { get; set; }
        public int Atitude { get; set; }
        public int Nivel { get; set; }

        public Personagem Atualizar(string nome, string descricao, int valor, int atitude, int nivel, ENivelPrivilegio nivelPrivilegio)
        {
            Nome = nome;
            Descricao = descricao;
            Valor = valor;
            Atitude = atitude;
            Nivel = nivel;
            NivelPrivilegio = nivelPrivilegio;
            Inventario = new Inventario();
            Imagem = null;
            return this;
        }


        public int? InventarioId { get; set; }

        public ENivelPrivilegio NivelPrivilegio { get; set; }

        public Imagem? Imagem { get; set; }

        public Inventario Inventario { get; private set; }


        public Personagem DefinirImagem(Imagem imagem)
        {
            Imagem = imagem;
            return this;
        }


        public static Personagem NovoNpc(string nome, string descricao, int valor, int atitude, int nivel)
        {
            return new Personagem(imagemId: null, nome, descricao, valor, atitude, nivel, ENivelPrivilegio.NaoJogador);
        }

        public static Personagem NovoJogador(string nome, string descricao, int valor, int atitude, int nivel)
        {
            return new Personagem(imagemId: null, nome, descricao, valor, atitude, nivel, ENivelPrivilegio.Jogador);
        }

        public static Personagem NovoMestre(string nome, string descricao, int valor, int atitude, int nivel)
        {
            return new Personagem(imagemId: null, nome, descricao, valor, atitude, nivel, ENivelPrivilegio.Mestre);
        }
    }

    public enum ENivelPrivilegio
    {
        NaoJogador = 1,
        Jogador = 2,
        Mestre = 3
    }
}
