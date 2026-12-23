namespace DivinityOriginalSin.WepApi.Core
{
    public abstract class Entity
    {
        public int Id { get; set; }
        public bool Excluido { get; private set; } = false;
        public DateTime CriadoEm { get; set; } = DateTime.Now;


        public virtual Entity Excluir()
        {
            Excluido = true;
            return this;
        }
    }
}
