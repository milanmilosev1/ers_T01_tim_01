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
        public ICollection<Guid> IDParfemaLista { get; set; }

        public Ambalaza()
        {
            Id = Guid.Empty;
            NazivAmbalaze = string.Empty;
            AdresaPosiljaoca = string.Empty;
            IdSkladista = Guid.Empty;
            StatusPosiljke = StatusPosiljke.UNDEFINED;
            IDParfemaLista = new List<Guid>();
        }

        public Ambalaza(Guid id, string nazivAmbalaze, string adresaPosiljaoca, Guid idSkladista, StatusPosiljke statusPosiljke, ICollection<Guid> idParfemaLista)
        {
            Id = id;
            NazivAmbalaze = nazivAmbalaze;
            AdresaPosiljaoca = adresaPosiljaoca;
            IdSkladista = idSkladista;
            StatusPosiljke = statusPosiljke;
            IDParfemaLista = idParfemaLista;
        }
    }
}
