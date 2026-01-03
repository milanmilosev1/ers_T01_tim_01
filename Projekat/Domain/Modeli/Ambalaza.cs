using Domain.Enumeracije;

namespace Domain.Modeli
{
    public class Ambalaza
    {
        public Guid Id { get; set; }
        public string NazivAmbalaze { get; set; } = string.Empty;
        public string AdresaPosiljaoca { get; set; } = string.Empty;
        public Guid IdSkladista { get; set; }
        public StatusPosiljke StatusPosiljke { get; set; }
        public ICollection<string> IDParfemaLista { get; set; }
    }
}
